local source = input.source
local connection = read('connection', source.connectionId)
if not callerConnected(source.userId, source.connectionId) then return failure('ConnectionRequired') end
-- The source device is a property of the authenticated connection, never a client-selected ID.
local sourceDeviceId = connection.hostDeviceId ~= '' and connection.hostDeviceId or cjson.null
if (source.deviceId or cjson.null) ~= sourceDeviceId then return failure('ConnectionRequired') end
source.deviceId = sourceDeviceId
if source.deviceId == input.targetDeviceId then return failure('SelfConnection') end
if redis.call('EXISTS', key('rejection-cooldown', input.targetDeviceId .. ':' .. source.userId)) == 1 then
    return failure('ConnectionCooldown')
end
if deviceOffline(source) or redis.call('EXISTS', key('offline', input.targetDeviceId)) == 1 then
    return failure('DeviceOffline')
end
if hasDevice(source) then
    local sourceHost = read('host', source.deviceId)
    if not sourceHost or sourceHost.connectionId ~= source.connectionId or sourceHost.userId ~= source.userId
        or not agentEnabled(source.deviceId, sourceHost.agentVersion) then return failure('DeviceOffline') end
end
local target = read('host', input.targetDeviceId)
local targetAgent = target and read('connection', target.connectionId)
if not targetAgent or targetAgent.userId ~= target.userId or targetAgent.hostDeviceId ~= target.deviceId
    or not agentEnabled(target.deviceId, target.agentVersion) then
    return failure('DeviceOffline')
end
if source.connectionId == target.connectionId then return failure('SelfConnection') end
if (hasDevice(source) and redis.call('EXISTS', key('busy', source.deviceId)) == 1)
    or redis.call('EXISTS', key('busy', target.deviceId)) == 1 then
    return failure('DeviceBusy')
end
-- Count only requests that passed ownership, authenticated-agent, cooldown and availability checks.
local requestKey = key('connection-request-rate', target.deviceId)
if tonumber(redis.call('GET', requestKey) or '0') >= input.requestLimit then return failure('ConnectionRateLimited') end
if redis.call('INCR', requestKey) == 1 then redis.call('PEXPIRE', requestKey, 60000) end
local session = {
    sourceStatusVersion = hasDevice(source) and (read('device-status', source.deviceId) or {}).version or 0,
    targetStatusVersion = (read('device-status', input.targetDeviceId) or {}).version or 0,
    id = input.id, source = source, target = target, createdAt = now,
    expiresAt = now + input.pendingTimeout, state = 0, version = 1,
    acceptedAt = cjson.null, endedAt = cjson.null, endReason = cjson.null,
    negotiationState = 0, negotiationExpiresAt = cjson.null,
    sourceConnectionState = 0, targetConnectionState = 0,
    connectionExpiresAt = cjson.null, recoveryExpiresAt = cjson.null, connectedAt = cjson.null
}
save(session, nil, leaseDeadline(session))
return cjson.encode({session = session})
