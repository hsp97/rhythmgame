namespace RhythmGame.Application.Play
{
    public class CheatDetectedException : Exception
    {
        public string Reason { get; }
        public CheatDetectedException(string reason)
            : base($"Cheat detected: {reason}") => Reason = reason;
    }
}