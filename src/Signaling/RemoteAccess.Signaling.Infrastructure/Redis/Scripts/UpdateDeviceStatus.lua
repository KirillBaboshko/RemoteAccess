-- Delayed Offline still ends older sessions, but never a session created after a newer Online.
if not input.isOnline or not input.isAgentEnabled then finishDeviceSession(input.deviceId, 9, input.statusVersion) end -- DeviceOffline
local current = read('device-status', input.deviceId)
if current and (current.version > input.statusVersion or
    (current.version == input.statusVersion and (current.agentVersion or 0) >= input.agentVersion)) then return '{}' end
redis.call('SET', key('device-status', input.deviceId), cjson.encode({version = input.statusVersion,
    isOnline = input.isOnline, agentVersion = input.agentVersion, isAgentEnabled = input.isAgentEnabled}))
local host = read('host', input.deviceId)
if not input.isAgentEnabled or (host and host.agentVersion ~= input.agentVersion) then
    if host then
        local connection = read('connection', host.connectionId)
        if connection and connection.hostDeviceId == input.deviceId then
            connection.hostDeviceId = ''
            redis.call('SET', key('connection', host.connectionId), cjson.encode(connection), 'PX', connectionLease)
        end
    end
    redis.call('DEL', key('host', input.deviceId))
    redis.call('ZREM', hostDeadlines, input.deviceId)
end
if input.isOnline and input.isAgentEnabled then
    redis.call('DEL', key('offline', input.deviceId))
else
    redis.call('SET', key('offline', input.deviceId), '1')
end
recordAvailability({input.deviceId})
return '{}'
