local confirmed = 0
for _, item in ipairs(input.snapshots) do
    if redis.call('HGET', positions, item.sessionId) == item.position then
        local session = snapshot(item.position)
        if session and session.id == item.sessionId and terminal(session) then
            -- Повторное подтверждение после сбоя не продлевает срок хранения.
            redis.call('ZADD', cleanup, 'NX', now + input.retention, item.position)
            confirmed = confirmed + 1
        end
    end
end
return cjson.encode(confirmed)
