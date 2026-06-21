namespace RhythmGame.Application.Common
{
    public class IdempotencyConflictException : Exception
    {
        public IdempotencyConflictException(string message, Exception inner) : base(message, inner) { }
    }
}