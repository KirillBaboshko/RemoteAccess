local input = cjson.decode(ARGV[1])
local clock = redis.call('TIME')
local now = tonumber(clock[1]) * 1000 + math.floor(tonumber(clock[2]) / 1000)
local events, positions, cleanup, readers, leases = KEYS[1], KEYS[2], KEYS[3], KEYS[4], KEYS[5]
local function decimalLess(a, b)
    if #a ~= #b then return #a < #b end
    return a < b
end
local function before(a, b)
    local am, as = string.match(a, '^(%d+)%-(%d+)$')
    local bm, bs = string.match(b, '^(%d+)%-(%d+)$')
    if am ~= bm then return decimalLess(am, bm) end
    return decimalLess(as, bs)
end
local function terminal(session)
    return session.state == 2 or session.state == 3 or session.state == 4
end
local function snapshot(position)
    local entries = redis.call('XRANGE', events, position, position)
    if #entries == 0 then return nil end
    local fields = entries[1][2]
    for i = 1, #fields, 2 do
        if fields[i] == 'session' then return cjson.decode(fields[i + 1]) end
    end
end
