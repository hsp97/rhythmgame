namespace RhythmGame.Application.Gacha
{
    public class GetGachaHistoryUseCase
    {
        private readonly IGachaRepository _gachaRepository;

        public GetGachaHistoryUseCase(IGachaRepository gachaRepository)
        {
            _gachaRepository = gachaRepository;
        }

        public Task<IReadOnlyList<GachaHistoryItemDto>> ExecuteAsync(long userId, CancellationToken ct = default)
        {
            return _gachaRepository.GetHistoryAsync(userId, ct);
        }
    }
}
