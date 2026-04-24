local tokens_key = KEYS[1]
local timestamp_key = KEYS[2]

local capacity = tonumber(ARGV[1])
local refill_rate = tonumber(ARGV[2])
local now = tonumber(ARGV[3])
local requested = tonumber(ARGV[4])

-- Get current tokens
local tokens = tonumber(redis.call("GET", tokens_key))
if tokens == nil then
    tokens = capacity
end

-- Get last refill time
local last_refill = tonumber(redis.call("GET", timestamp_key))
if last_refill == nil then
    last_refill = now
end

-- Calculate new tokens
local delta = math.max(0, now - last_refill)
local refill = delta * refill_rate
tokens = math.min(capacity, tokens + refill)

-- Check if request can be served
if tokens < requested then
    return {0, tokens}
end

-- Deduct tokens
tokens = tokens - requested

-- Save state
redis.call("SET", tokens_key, tokens)
redis.call("SET", timestamp_key, now)

return {1, tokens}