using Microsoft.EntityFrameworkCore;
using RhythmGame.Application.Gacha;
using RhythmGame.Domain.Entities;

namespace RhythmGame.Infrastructure.Persistence
{
    public class GachaRepository : IGachaRepository
    {
        private readonly RhythmGameDbContext _db;

        public GachaRepository(RhythmGameDbContext db)
        {
            _db = db;
        }

        public void AddGachaPull(GachaPull pull)
        {
            _db.GachaPulls.Add(pull);
        }

        public void AddInventory(Inventory inventory)
        {
            _db.Inventory.Add(inventory);
        }

        public async Task<GachaPull?> GetByIdempotencyKeyAsync(long userId, string key, CancellationToken ct = default)
        {
            return await _db.GachaPulls.FirstOrDefaultAsync(g => g.UserId == userId && g.IdempotencyKey == key, ct);
        }

        public async Task<IReadOnlyList<int>> GetSongIdsByRarityAsync(SongRarity rarity, CancellationToken ct = default)
        {
            return await _db.Songs
                        .Where(s => s.Rarity == rarity)
                        .Select(s => s.Id)
                        .ToListAsync(ct);
        }

        public async Task<bool> OwnsSongAsync(long userId, int songId, CancellationToken ct = default)
        {
            return await _db.Inventory.AnyAsync(i => i.UserId == userId && i.SongId == songId, ct);
        }
        
        public Task<SongRarity> GetRarityBySongIdAsync(int songId, CancellationToken ct = default)
        {
            return _db.Songs.Where(s => s.Id == songId).Select(s => s.Rarity).FirstAsync(ct);
        }
            
    }
}