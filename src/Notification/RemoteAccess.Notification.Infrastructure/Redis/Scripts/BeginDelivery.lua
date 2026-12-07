local data = cjson.decode(ARGV[1])
if redis.call('HGET', KEYS[1], 'operation') ~= data.operationId
    or redis.call('HEXISTS', KEYS[1], 'sent') == 1
    or redis.call('HEXISTS', KEYS[1], 'verified') == 1 then return '0' end
if redis.call('SET', KEYS[2], data.deliveryId, 'NX', 'EX', data.leaseSeconds) then return '1' end
return '2'
