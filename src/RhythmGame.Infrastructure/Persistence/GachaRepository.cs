using Microsoft.EntityFrameworkCore;
using RhythmGame.Application.Gacha;
using RhythmGame.Domain.Entities;
using RhythmGame.Domain.Gacha;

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

        public async Task<IReadOnlyList<GachaCandidate>> GetUnownedCandidatesAsync(long userId, CancellationToken ct = default)
        {
            return await _db.Songs
                        .Where(s => !s.IsFree && s.IsPlayable
                                 && !_db.Inventory.Any(i => i.UserId == userId && i.SongId == s.Id))
                        .Select(s => new GachaCandidate(s.Id, s.Rarity))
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

        public async Task<IReadOnlyList<GachaHistoryItemDto>> GetHistoryAsync(long userId, CancellationToken ct = default)
        {
            return await (
                from pull in _db.GachaPulls
                join song in _db.Songs on pull.SongId equals song.Id
                where pull.UserId == userId
                orderby pull.CreatedAt descending
                select new GachaHistoryItemDto(
                    song.Id,
                    song.Title,
                    song.Rarity,
                    pull.WasDuplicate,
                    pull.RefundedCoin,
                    pull.CreatedAt
                    )
                ).Take(20).ToListAsync(ct);
        }
    }
}