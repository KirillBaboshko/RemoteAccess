for _, reader in ipairs(redis.call('ZRANGEBYSCORE', leases, '-inf', now, 'LIMIT', 0, 100)) do
    redis.call('HDEL', readers, reader)
    redis.call('ZREM', leases, reader)
end
local minimum
for _, reader in ipairs(redis.call('ZRANGEBYSCORE', leases, now, '+inf')) do
    local position = redis.call('HGET', readers, reader)
    if position and (not minimum or before(position, minimum)) then minimum = position end
end
local deleted = 0
for _, position in ipairs(redis.call('ZRANGEBYSCORE', cleanup, '-inf', now, 'LIMIT', 0, 100)) do
    if not minimum or not before(minimum, position) then
        local session = snapshot(position)
        if session and terminal(session) then
            if redis.call('HGET', positions, session.id) == position then
                redis.call('HDEL', positions, session.id)
            end
            redis.call('XDEL', events, position)
            deleted = deleted + 1
        end
        redis.call('ZREM', cleanup, position)
    end
end
return cjson.encode(deleted)
