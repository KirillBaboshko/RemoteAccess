local input = cjson.decode(ARGV[1])
local count = tonumber(redis.call('GET', KEYS[1]) or '0')
if count >= input.limit then return 'false' end
count = redis.call('INCR', KEYS[1])
if count == 1 then redis.call('PEXPIRE', KEYS[1], input.window) end
return 'true'
