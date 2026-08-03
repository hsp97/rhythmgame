namespace RhythmGame.Domain.Entities
{
    // 곡 난이도
    public enum SongDifficulty
    {
        Easy = 1,
        Normal = 2,
        Hard = 3
    }

    public class SongChart
    {
        // 표시용 난이도
        public const int MinLevel = 1;
        public const int MaxLevel = 15;

        // (SongId, KeyMode, Difficulty) 가 복합 기본키
        public int SongId { get; private set; }
        public int KeyMode { get; private set; }
        public SongDifficulty Difficulty { get; private set; }

        // 목록 패널에 띄우는 난이도 수치
        public int Level { get; private set; }

        // 채보 노트 수
        public int NoteCount { get; private set; }

        // 무결성 검증용 해시 (현재는 사용 x, 차후 채보 버전 체크용으로 사용)
        public string ChartHash { get; private set; } = string.Empty;

        private SongChart() { }

        public static SongChart Create(
            int songId,
            int keyMode,
            SongDifficulty difficulty,
            int level,
            int noteCount,
            string chartHash
            )
        {
            if (keyMode != 4 && keyMode != 6)
            {
                throw new ArgumentOutOfRangeException(nameof(keyMode), "keyMode는 4 또는 6입니다.");
            }

            if (!Enum.IsDefined(difficulty))
            {
                throw new ArgumentOutOfRangeException(nameof(difficulty), "정의되지 않은 난이도입니다.");
            }

            if (level < MinLevel || level > MaxLevel)
            {
                throw new ArgumentOutOfRangeException(nameof(level), $"레벨은 {MinLevel}~{MaxLevel} 범위입니다.");
            }

            if (noteCount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(noteCount), "노트 수는 1 이상이어야 합니다.");
            }

            if (string.IsNullOrWhiteSpace(chartHash))
            {
                throw new ArgumentException("ChartHash is required.", nameof(chartHash));
            }

            return new SongChart
            {
                SongId = songId,
                KeyMode = keyMode,
                Difficulty = difficulty,
                Level = level,
                NoteCount = noteCount,
                ChartHash = chartHash
            };
        }
    }
}