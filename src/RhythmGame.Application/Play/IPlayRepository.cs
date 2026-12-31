using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Play
{
    public interface IPlayRepository
    {
        // 플레이 세션 추가 (쓰기 — SaveChanges는 UseCase/UoW가)
        void AddPlaySession(PlaySession session);

        // 토큰으로 세션 조회
        Task<PlaySession?> GetBySessionTokenAsync(Guid sessionToken, CancellationToken ct = default);

        // 점수 기록 (저장은 UoW)
        void AddScore(Score score);

        // 의심 로그 추가
        void AddSuspiciousLog(SuspiciousLog log);

        // 유저가 클리어한 채보별 최고 클리어율
        Task<IReadOnlyList<ClearRecordDto>> GetClearRecordsAsync(long userId, CancellationToken ct = default);
    }
}