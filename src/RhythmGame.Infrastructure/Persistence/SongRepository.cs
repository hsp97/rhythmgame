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

        // async 쓰는 이유
        // 메서드 반환 타입 IReadOnlyList<Song> 를 반환
        // ToListAsync 은 List<Song> 반환
        // async/await 쓰면: await가 List로 풀고, return 시 IReadOnlyList로 자동 변환됨 
        // try / catch 있을 때도 생략하면 안됨 (예외/정리가 호출자에게 미뤄짐)
        public async Task<IReadOnlyList<Song>> GetAllAsync(CancellationToken ct = default)
        {
            return await _db.Songs
                .Include(s => s.Charts)
                .OrderBy(s => s.Rarity)
                .ThenBy(s => s.Title)
                .ToListAsync(ct);
        }

        public async Task<bool> ExistsAsync(int songId, CancellationToken ct = default)
        {
            return await _db.Songs.AnyAsync(s => s.Id == songId, ct);
        }

        public async Task<Song?> GetByIdAsync(int songId, CancellationToken ct = default)
        {
            return await _db.Songs.Include(s => s.Charts).FirstOrDefaultAsync(s => s.Id == songId, ct);
        }
    }
}