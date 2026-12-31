namespace RhythmGame.Application.Play
{
    // 곡 선택 목록에 표시할 내 채보별 최고 클리어율
    public class GetClearRecordsUseCase
    {
        private readonly IPlayRepository _playRepository;

        public GetClearRecordsUseCase(IPlayRepository playRepository)
        {
            _playRepository = playRepository;
        }

        public Task<IReadOnlyList<ClearRecordDto>> ExecuteAsync(long userId, CancellationToken ct = default)
        {
            return _playRepository.GetClearRecordsAsync(userId, ct);
        }
    }
}
