using Microsoft.EntityFrameworkCore;
using RhythmGame.Application.Play;
using RhythmGame.Domain.Entities;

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

        public void AddCoinGrant(CoinGrant grant)
        {
            _db.CoinGrants.Add(grant);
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
    }
}