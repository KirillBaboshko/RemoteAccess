if input.action == 'remove' then
    redis.call('HDEL', readers, input.readerId)
    redis.call('ZREM', leases, input.readerId)
    return cjson.encode('0-0')
end
local position = input.position
if input.action == 'register' then
    local entries = redis.call('XREVRANGE', events, '+', '-', 'COUNT', 1)
    position = #entries == 0 and '0-0' or entries[1][1]
else
    local previous = redis.call('HGET', readers, input.readerId)
    if previous and before(position, previous) then position = previous end
end
redis.call('HSET', readers, input.readerId, position)
redis.call('ZADD', leases, now + input.lease, input.readerId)
return cjson.encode(position)
