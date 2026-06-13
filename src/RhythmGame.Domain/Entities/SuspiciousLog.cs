namespace RhythmGame.Domain.Entities
{
    // 치트 의심 로그 엔티티
    public class SuspiciousLog
    {
        public long Id { get; private set; }
        public long UserId { get; private set; }
        public string Reason { get; private set; } = string.Empty;
        public string Detail { get; private set; } = "{}";  // jsonb 로

        public DateTime CreatedAt { get; private set; }

        private SuspiciousLog() { }

        public static SuspiciousLog Create(long id, long userId, string reason, string detail) 
        {
            return new SuspiciousLog
            {
                UserId = userId,
                Reason = reason,
                Detail = string.IsNullOrWhiteSpace(detail) ? detail : "{}",
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
