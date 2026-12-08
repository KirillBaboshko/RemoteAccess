-- Delayed Offline still ends older sessions, but never a session created after a newer Online.
if not input.isOnline then finishDeviceSession(input.deviceId, 9, input.statusVersion) end -- DeviceOffline
local current = read('device-status', input.deviceId)
if current and current.version >= input.statusVersion then return '{}' end
redis.call('SET', key('device-status', input.deviceId), cjson.encode({version = input.statusVersion, isOnline = input.isOnline}))
if input.isOnline then
    redis.call('DEL', key('offline', input.deviceId))
else
    redis.call('SET', key('offline', input.deviceId), '1')
end
recordAvailability({input.deviceId})
return '{}'
