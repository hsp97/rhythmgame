using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Songs
{
	public interface ISongRepository
	{
		Task<IReadOnlyList<Song>> GetAllAsync(CancellationToken ct = default);

		Task<bool> ExistsAsync(int songId, CancellationToken ct = default);
	}
}