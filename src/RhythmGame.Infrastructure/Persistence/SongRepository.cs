using Microsoft.EntityFrameworkCore;
using RhythmGame.Application.Songs;
using RhythmGame.Domain.Entities;

namespace RhythmGame.Infrastructure.Persistence
{
    public class SongRepository : ISongRepository
    {
        private readonly RhythmGameDbContext _db;

        public SongRepository(RhythmGameDbContext db)
        {
            _db = db;
        }

        public async Task<IReadOnlyList<Song>> GetAllAsync(CancellationToken ct = default)
        {
            return await _db.Songs.OrderBy(s => s.Id).ToListAsync(ct);
        }
    }
}