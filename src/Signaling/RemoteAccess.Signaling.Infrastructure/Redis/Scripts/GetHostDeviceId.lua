if not callerConnected(input.userId, input.connectionId) then return failure('ConnectionRequired') end
local connection = read('connection', input.connectionId)
if connection.hostDeviceId == '' then return '{}' end
local host = read('host', connection.hostDeviceId)
if not host or host.connectionId ~= input.connectionId or host.userId ~= input.userId
    or not agentEnabled(host.deviceId, host.agentVersion) then return failure('DeviceOffline') end
return cjson.encode({deviceId = host.deviceId})
