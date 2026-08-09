using RhythmGame.Application.Ranking;
using RhythmGame.Domain.Entities;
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

        // 곡별 ZSET 키: rank:song:{songId}:{keyMode}[:{difficulty}]
        //
        // Normal만 접미사를 붙이지 않는다. 난이도 도입 이전에 쌓인 키가 곧 NORMAL 리더보드
        private static string Key(int songId, int keyMode, SongDifficulty difficulty)
        {
            return difficulty == SongDifficulty.Normal
                ? $"rank:song:{songId}:{keyMode}"
                : $"rank:song:{songId}:{keyMode}:{difficulty.ToString().ToLowerInvariant()}";
        }


        // 상위 데이터
        public async Task<IReadOnlyList<RankingEntry>> GetTopAsync(int songId, int keyMode, SongDifficulty difficulty, int count)
        {
            var db = _redis.GetDatabase();
            var entries = await db.SortedSetRangeByRankWithScoresAsync(Key(songId, keyMode, difficulty), 0, count - 1, Order.Descending);

            var result = new List<RankingEntry>();
            for (int i = 0; i < entries.Length; i++) 
            {
                result.Add(new RankingEntry((long)entries[i].Element, i+1, (int)entries[i].Score));
            }

            return result;
        }

        // 유저 랭크
        public async Task<RankingEntry?> GetUserRankAsync(int songId, int keyMode, SongDifficulty difficulty, long userId)
        {
            var db = _redis.GetDatabase();
            var key = Key(songId, keyMode, difficulty);

            long? rank = await db.SortedSetRankAsync(key, userId, Order.Descending);
            if(rank == null)
            {
                return null;
            }

            double? score = await db.SortedSetScoreAsync(key, userId);
            return new RankingEntry(userId, rank.Value +1, (int)(score ?? 0));
        }

        // 스코어 업데이트
        public async Task UpdateScoreAsync(int songId, int keyMode, SongDifficulty difficulty, long userId, int score)
        {
            var db = _redis.GetDatabase();
            await db.SortedSetAddAsync(Key(songId, keyMode, difficulty), userId, score, SortedSetWhen.GreaterThan);
        }
    }
}
