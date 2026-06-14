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
    }
}