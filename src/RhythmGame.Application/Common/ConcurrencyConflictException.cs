namespace RhythmGame.Application.Common;

// 낙관적 동시성 충돌 감지 시. EF Core의 DbUpdateConcurrencyException을 추상화
public class ConcurrencyConflictException : Exception
{
    public ConcurrencyConflictException(string message, Exception? inner = null)
        : base(message, inner) { }
}