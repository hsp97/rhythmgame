using RhythmGame.Application.Ranking;
using StackExchange.Redis;

namespace RhythmGame.Infrastructure.Ranking
{
    public class RedisRankingService : IRankingService
    {
        private readonly IConnectionMultiplexer _redis;

        public RedisRankingService(IConnectionMultiplexer redis)
        {
            _redis = redis;
        }

        // 곡별 ZEST 키: rank:song:{songId}
        private static string Key(int songId)
        {
            return $"rank:song:{songId}";
        }

        // 상위 데이터
        public async Task<IReadOnlyList<RankingEntry>> GetTopAsync(int songId, int count)
        {
            var db = _redis.GetDatabase();
            var entries = await db.SortedSetRangeByRankWithScoresAsync(Key(songId),0,count-1,Order.Descending);

            var result = new List<RankingEntry>();
            for (int i = 0; i < entries.Length; i++) 
            {
                result.Add(new RankingEntry((long)entries[i].Element, i+1, (int)entries[i].Score));
            }

            return result;
        }

        // 유저 랭크
        public async Task<RankingEntry?> GetUserRankAsync(int songId, long userId)
        {
            var db = _redis.GetDatabase();
            var key = Key(songId);

            long? rank = await db.SortedSetRankAsync(key, userId, Order.Descending);
            if(rank == null)
            {
                return null;
            }

            double? score = await db.SortedSetScoreAsync(key, userId);
            return new RankingEntry(userId, rank.Value +1, (int)(score ?? 0));
        }

        // 스코어 업데이트
        public async Task UpdateScoreAsync(int songId, long userId, int score)
        {
            var db = _redis.GetDatabase();
            await db.SortedSetAddAsync(Key(songId), userId, score, SortedSetWhen.GreaterThan);
        }
    }
}
