if redis.call('GET', KEYS[2]) == ARGV[2] then
    if redis.call('HGET', KEYS[1], 'operation') == ARGV[1] then redis.call('HSET', KEYS[1], 'sent', 1) end
    redis.call('DEL', KEYS[2])
end
return 'true'
