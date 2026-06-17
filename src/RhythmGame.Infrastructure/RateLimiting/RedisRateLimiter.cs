using RhythmGame.Application.Common;
using StackExchange.Redis;

namespace RhythmGame.Infrastructure.RateLimiting
{
    public class RedisRateLimiter : IRateLimiter
    {
        private readonly IConnectionMultiplexer _redis;

        public RedisRateLimiter(IConnectionMultiplexer redis)
        {
            _redis = redis;
        }

        public async Task<bool> TryAcquireAsync(string key, int limit, int windowSeconds)
        {
            var db = _redis.GetDatabase();

            // INCR == increment : 카운터+1 
            long count = await db.StringIncrementAsync(key);

            if(count == 1)
            {
                // 첫 요청 시 key에 만료시간 설정
                await db.KeyExpireAsync(key, TimeSpan.FromSeconds(windowSeconds));
            }

            return count <= limit;
        }
    }
}
