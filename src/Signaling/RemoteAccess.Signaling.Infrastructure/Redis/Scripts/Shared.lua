local node = ARGV[1]
local connectionLease, sessionLease, grace = tonumber(ARGV[2]), tonumber(ARGV[3]), tonumber(ARGV[4])
local negotiationTimeout = tonumber(ARGV[5])
local connectionTimeout, recoveryTimeout = tonumber(ARGV[6]), tonumber(ARGV[7])
local input = cjson.decode(ARGV[8])
local clock = redis.call('TIME')
local now = tonumber(clock[1]) * 1000 + math.floor(tonumber(clock[2]) / 1000)
local prefixes = { connection = KEYS[1], host = KEYS[2], session = KEYS[3], busy = KEYS[4], ['connection-sessions'] = KEYS[5] }
local deadlines, events = KEYS[6], KEYS[7]
local availabilityEvents, hostDeadlines = KEYS[8], KEYS[9]
prefixes.closed = KEYS[10]
local sessionEventPositions = KEYS[11]
prefixes.offline = KEYS[12]
prefixes['device-status'] = KEYS[13]
prefixes['rejection-cooldown'] = KEYS[14]
prefixes['connection-request-rate'] = KEYS[15]
local function key(kind, id) return prefixes[kind] .. id end
local function read(kind, id)
    local value = redis.call('GET', key(kind, id))
    if value then return cjson.decode(value), value end
end
local function failure(code) return cjson.encode({error = code}) end
local function hasDevice(participant)
    return participant.deviceId and participant.deviceId ~= cjson.null
end
local function sessionDeviceIds(session)
    local deviceIds = {}
    for _, participant in ipairs({session.source, session.target}) do
        if hasDevice(participant) then table.insert(deviceIds, participant.deviceId) end
    end
    return deviceIds
end
local function deviceOffline(participant)
    return hasDevice(participant) and redis.call('EXISTS', key('offline', participant.deviceId)) == 1
end
local function recordAvailability(deviceIds)
    redis.call('XADD', availabilityEvents, 'MAXLEN', '~', 10000, '*', 'change', cjson.encode({deviceIds = deviceIds}))
end
local function expireLater(k, deadline)
    if redis.call('PTTL', k) < deadline - now then redis.call('PEXPIREAT', k, deadline) end
end
local function releaseDevice(device, sessionId)
    local k = key('busy', device)
    if redis.call('GET', k) == sessionId then redis.call('DEL', k) end
end
local function record(session)
    local previous = redis.call('HGET', sessionEventPositions, session.id)
    if previous then redis.call('XDEL', events, previous) end
    local position = redis.call('XADD', events, '*', 'session', cjson.encode(session))
    redis.call('HSET', sessionEventPositions, session.id, position)
end
local function lastSession(id)
    local position = redis.call('HGET', sessionEventPositions, id)
    if not position then return nil end
    local entries = redis.call('XRANGE', events, position, position)
    if #entries == 0 then return nil end
    local raw = entries[1][2][2]
    return cjson.decode(raw), raw
end
local function isActive(session)
    return session.state == 1 or session.state == 5 or session.state == 6
end
local function participantRole(session, userId, connectionId)
    if session.source.userId == userId and session.source.connectionId == connectionId then return 'source' end
    if session.target.userId == userId and session.target.connectionId == connectionId then return 'target' end
end
local function callerConnected(userId, connectionId)
    local connection = read('connection', connectionId)
    return connection and connection.userId == userId and connection.nodeId == node
end
local function agentEnabled(deviceId, agentVersion)
    local status = read('device-status', deviceId)
    return status and status.isAgentEnabled and status.agentVersion == agentVersion
end
local function negotiationDeadline(session)
    if session.state ~= 1 or session.negotiationState == 3 then return nil end
    local deadline = session.negotiationExpiresAt
    if not deadline or deadline == cjson.null then return session.acceptedAt + negotiationTimeout end
    return deadline
end
local function activeDeadline(session)
    if session.state == 0 then return session.expiresAt, 3 end -- Timeout
    local negotiation = negotiationDeadline(session)
    if negotiation then return negotiation, 4 end -- NegotiationTimeout
    if session.state == 1 and session.negotiationState == 3 then
        local deadline = session.connectionExpiresAt
        if not deadline or deadline == cjson.null then
            deadline = session.acceptedAt + negotiationTimeout + connectionTimeout
        end
        return deadline, 5 -- ConnectionTimeout
    end
    if session.state == 6 then return session.recoveryExpiresAt, 8 end -- RecoveryTimeout
end
local function leaseDeadline(session)
    local deadline = now + sessionLease
    for _, participant in ipairs({session.source, session.target}) do
        local ttl = redis.call('PTTL', key('connection', participant.connectionId))
        deadline = math.min(deadline, now + math.max(0, ttl))
    end
    local active = activeDeadline(session)
    if active then return math.min(deadline, active) end
    return deadline
end
local function save(session, previous, deadline)
    session.updatedAt = now
    local raw = cjson.encode(session)
    if previous then redis.call('ZREM', deadlines, previous) end
    redis.call('SET', key('session', session.id), raw, 'PXAT', deadline + grace)
    for _, participant in ipairs({session.source, session.target}) do
        if hasDevice(participant) then
            redis.call('SET', key('busy', participant.deviceId), session.id, 'PXAT', deadline + grace)
        end
        local index = key('connection-sessions', participant.connectionId)
        redis.call('SADD', index, session.id)
        expireLater(index, deadline + grace)
    end
    redis.call('ZADD', deadlines, deadline, raw)
    record(session)
    if not previous then recordAvailability(sessionDeviceIds(session)) end
end
local function finish(session, raw, state, reason)
    redis.call('DEL', key('session', session.id))
    redis.call('ZREM', deadlines, raw)
    for _, participant in ipairs({session.source, session.target}) do
        if hasDevice(participant) then releaseDevice(participant.deviceId, session.id) end
        redis.call('SREM', key('connection-sessions', participant.connectionId), session.id)
    end
    session.state, session.endReason, session.endedAt, session.updatedAt = state, reason, now, now
    session.version = session.version + 1
    record(session)
    recordAvailability(sessionDeviceIds(session))
    return session
end
local function finishDeviceSession(deviceId, reason, statusVersion)
    local id = redis.call('GET', key('busy', deviceId))
    local session, raw
    if id then session, raw = read('session', id) end
    if not session and id then
        session, raw = lastSession(id)
    end
    if session and (session.state == 0 or isActive(session)) then
        local version = session.source.deviceId == deviceId and session.sourceStatusVersion or session.targetStatusVersion
        if statusVersion and (version or 0) > statusVersion then return nil end
        return finish(session, raw, 3, reason)
    end
end
local function canRenew(session)
    return read('connection', session.source.connectionId) and read('connection', session.target.connectionId)
        and (not hasDevice(session.source) or redis.call('GET', key('busy', session.source.deviceId)) == session.id)
        and redis.call('GET', key('busy', session.target.deviceId)) == session.id
end
local function renewSession(session, raw)
    local active = activeDeadline(session)
    if active and active <= now then return end
    local deadline = leaseDeadline(session)
    redis.call('PEXPIREAT', key('session', session.id), deadline + grace)
    for _, participant in ipairs({session.source, session.target}) do
        if hasDevice(participant) then redis.call('PEXPIREAT', key('busy', participant.deviceId), deadline + grace) end
        expireLater(key('connection-sessions', participant.connectionId), deadline + grace)
    end
    redis.call('ZADD', deadlines, deadline, raw)
end
