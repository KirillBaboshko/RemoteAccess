local data = cjson.decode(ARGV[1])
if redis.call('EXISTS', KEYS[4]) == 1 then return 'true' end
if redis.call('EXISTS', KEYS[2]) == 1 or redis.call('HEXISTS', KEYS[1], 'verified') == 1
    or tonumber(redis.call('GET', KEYS[3]) or 0) >= data.maxAttempts then return 'false' end
redis.call('DEL', KEYS[1])
redis.call('HSET', KEYS[1], 'operation', data.operationId, 'digest', data.digest)
redis.call('EXPIRE', KEYS[1], data.lifetimeSeconds)
redis.call('SET', KEYS[2], 1, 'EX', data.resendSeconds)
redis.call('SET', KEYS[4], 1, 'EX', data.lifetimeSeconds)
return 'true'
