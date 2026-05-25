namespace RhythmGame.Application.Songs
{
    public interface IGetSongsUseCase
    {
        Task<IReadOnlyList<SongDto>> ExecuteAsync(CancellationToken ct = default);
    }
}