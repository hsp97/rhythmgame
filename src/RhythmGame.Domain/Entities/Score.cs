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

        // 플레이한 키모드 (4 / 6). 노트 수가 달라 최고점이 다르므로 랭킹은 키모드별로 분리
        public int KeyMode { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // 플레이한 난이도
        public SongDifficulty Difficulty { get; private set; }

        private Score() { }

        public static Score Create(
            long userId,
            int songId,
            int score,
            int perfect,
            int greate,
            int good,
            int miss,
            int maxCombo,
            int keyMode,
            SongDifficulty difficulty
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
                KeyMode = keyMode,
                Difficulty = difficulty,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
