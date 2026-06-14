using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Play
{
    public interface IPlayRepository
    {
        // 플레이 세션 추가 (쓰기 — SaveChanges는 UseCase/UoW가)
        void AddPlaySession(PlaySession session);
    }
}