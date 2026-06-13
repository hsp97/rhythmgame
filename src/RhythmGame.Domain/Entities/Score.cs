namespace RhythmGame.Domain.Entities
{
    public class Score
    {
        public long Id { get; private set; }
        public long UserId { get; private set; }
        public int SongId { get; private set; }
        public int ScoreValue { get; private set; }
        public int Perfect { get; private set; }
        public int Great { get; private set; }
        public int Good { get; private set; }
        public int Miss { get; private set; }
        public int MaxCombo { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private Score() { }

        public static Score Create(
            long userId,
            int songId,
            int score,
            int perfect,
            int greate,
            int good,
            int miss,
            int maxCombo
            )
        {
            return new Score
            {
                UserId = userId,
                SongId = songId,
                ScoreValue = score,
                Perfect = perfect,
                Great = greate,
                Good = good,
                Miss = miss,
                MaxCombo = maxCombo,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
