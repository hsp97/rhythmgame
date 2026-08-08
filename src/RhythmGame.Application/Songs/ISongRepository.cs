using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Songs
{
	public interface ISongRepository
	{
        // 채보(Song.Charts)까지 채워서 반환
        Task<IReadOnlyList<Song>> GetAllAsync(CancellationToken ct = default);

		Task<bool> ExistsAsync(int songId, CancellationToken ct = default);

        // 채보(Song.Charts)까지 채워서 반환
        Task<Song?> GetByIdAsync(int songId, CancellationToken ct = default);
    }
}