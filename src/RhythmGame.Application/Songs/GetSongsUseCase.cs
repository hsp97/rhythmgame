namespace RhythmGame.Application.Songs
{
    public class GetSongsUseCase : IGetSongsUseCase
    {
        private readonly ISongRepository _songRepository;
        public GetSongsUseCase(ISongRepository songRepository) 
        {
            _songRepository = songRepository;
        }

        public async Task<IReadOnlyList<SongDto>> ExecuteAsync(CancellationToken ct = default)
        {
            var songs = await _songRepository.GetAllAsync(ct);

            return songs.Select(s => new SongDto(
                Id: s.Id,
                Title: s.Title,
                Bpm: s.Bpm,
                DurationMs: s.DurationMs,
                NoteCount: s.NoteCount,
                Rarity: s.Rarity.ToString(),    // enum to string
                IsFree: s.IsFree,
                IsPlayable: s.IsPlayable
                )).ToList();
        }
    }
}