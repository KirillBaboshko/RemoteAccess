local data = cjson.decode(ARGV[1])
local digest = redis.call('HGET', KEYS[1], 'digest')
if not digest then return '"invalid"' end
local verified = redis.call('HGET', KEYS[1], 'verified')
if verified then
    if verified == data.ticketId and digest == data.digest then return '"ok"' end
    return '"invalid"'
end
local attempt = 'attempt:' .. data.operationId
local previous = redis.call('HGET', KEYS[1], attempt)
if previous then return cjson.encode(previous) end
if tonumber(redis.call('GET', KEYS[2]) or 0) >= data.maxAttempts then return '"blocked"' end
if digest == data.digest then
    redis.call('HSET', KEYS[1], 'verified', data.ticketId)
    redis.call('EXPIRE', KEYS[1], 60)
    return '"ok"'
end
local count = redis.call('INCR', KEYS[2])
if count == 1 then redis.call('EXPIRE', KEYS[2], data.lifetimeSeconds) end
local result = count >= data.maxAttempts and 'blocked' or 'invalid'
redis.call('HSET', KEYS[1], attempt, result)
return cjson.encode(result)
