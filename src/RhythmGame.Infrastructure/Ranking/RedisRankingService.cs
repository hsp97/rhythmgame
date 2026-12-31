using RhythmGame.Application.Ranking;
using RhythmGame.Domain.Entities;
using RhythmGame.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace RhythmGame.Infrastructure.Ranking
{
    public class RedisRankingService : IRankingService
    {
        private readonly IConnectionMultiplexer _redis;
        private readonly RhythmGameDbContext _context;

        public RedisRankingService(IConnectionMultiplexer redis, RhythmGameDbContext context)
        {
            _redis = redis;
            _context = context;
        }

        // Normal은 난이도 부분을 생략한다. 이관한 리더보드는 마지막에 버전을 붙인다.
        private async Task<string> GetBoardAsync(IDatabase db, int songId, int keyMode, SongDifficulty difficulty)
        {
            var key = difficulty == SongDifficulty.Normal
                ? $"rank:song:{songId}:{keyMode}"
                : $"rank:song:{songId}:{keyMode}:{difficulty.ToString().ToLowerInvariant()}";

            if (songId != 4 || keyMode is not (4 or 6) || difficulty is not (SongDifficulty.Normal or SongDifficulty.Hard))
                return key;

            // 이관 전 Normal과 Hard의 점수가 남은 키를 분리한다. 첫 요청이 점수 제출이어도
            // 기존 최고점을 먼저 읽고, 여러 서버에서 동시에 채울 때 높은 점수를 보존한다.
            key += ":v2";
            if (!await db.KeyExistsAsync(key))
            {
                var best = await _context.Scores
                    .Where(s => s.SongId == songId && s.KeyMode == keyMode && s.Difficulty == difficulty)
                    .GroupBy(s => s.UserId)
                    .Select(g => new { UserId = g.Key, Score = g.Max(s => s.ScoreValue) })
                    .ToListAsync();

                if (best.Count > 0)
                {
                    var entries = best.Select(s => new SortedSetEntry(s.UserId, s.Score)).ToArray();
                    await db.SortedSetAddAsync(key, entries, SortedSetWhen.GreaterThan);
                }
            }

            return key;
        }


        // 상위 데이터
        public async Task<IReadOnlyList<RankingEntry>> GetTopAsync(int songId, int keyMode, SongDifficulty difficulty, int count)
        {
            var db = _redis.GetDatabase();
            var key = await GetBoardAsync(db, songId, keyMode, difficulty);
            var entries = await db.SortedSetRangeByRankWithScoresAsync(key, 0, count - 1, Order.Descending);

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
            var key = await GetBoardAsync(db, songId, keyMode, difficulty);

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
            var key = await GetBoardAsync(db, songId, keyMode, difficulty);
            await db.SortedSetAddAsync(key, userId, score, SortedSetWhen.GreaterThan);
        }
    }
}
