using Microsoft.EntityFrameworkCore;
using RhythmGame.Application.Play;
using RhythmGame.Domain.Entities;
using RhythmGame.Domain.Play;

namespace RhythmGame.Infrastructure.Persistence
{
    public class PlayRepository : IPlayRepository
    {
        private readonly RhythmGameDbContext _db;

        public PlayRepository(RhythmGameDbContext db)
        {
            _db = db;
        }

        public void AddPlaySession(PlaySession session)
        {
            _db.PlaySessions.Add(session);
        }

        public void AddScore(Score score)
        {
            _db.Scores.Add(score);
        }

        public async Task<PlaySession?> GetBySessionTokenAsync(Guid sessionToken, CancellationToken ct = default)
        {
            return await _db.PlaySessions.FirstOrDefaultAsync(p => p.SessionToken == sessionToken, ct);
        }

        public void AddSuspiciousLog(SuspiciousLog log)
        {
            _db.SuspiciousLogs.Add(log);
        }

        public async Task<IReadOnlyList<ClearRecordDto>> GetClearRecordsAsync(long userId, CancellationToken ct = default)
        {
            var best = await _db.Scores
                .AsNoTracking()
                .Where(s => s.UserId == userId)
                .Select(s => new
                {
                    s.SongId,
                    s.KeyMode,
                    s.Difficulty,
                    s.ScoreValue,
                    s.Miss,
                    Total = s.Perfect + s.Great + s.Good + s.Miss
                })
                // 실패한 플레이는 제외 (PlayResultEvaluator와 같은 기준)
                .Where(s => s.Total > 0 && s.Miss <= s.Total * PlayConst.ClearFailMissRatio)
                .GroupBy(s => new { s.SongId, s.KeyMode, s.Difficulty })
                .Select(g => new
                {
                    g.Key.SongId,
                    g.Key.KeyMode,
                    g.Key.Difficulty,
                    // 판정 점수 합 / 전부 PERFECT일 때의 점수
                    ClearRate = g.Max(s => 100.0 * s.ScoreValue / (s.Total * PlayConst.PerfectScore))
                })
                .OrderBy(r => r.SongId).ThenBy(r => r.KeyMode).ThenBy(r => r.Difficulty)
                .ToListAsync(ct);

            return best
                .Select(r => new ClearRecordDto(r.SongId, r.KeyMode, r.Difficulty.ToString(), r.ClearRate))
                .ToList();
        }
    }
}