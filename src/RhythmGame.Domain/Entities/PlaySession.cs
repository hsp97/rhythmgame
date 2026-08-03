namespace RhythmGame.Domain.Entities
{
    public class PlaySession
    {
        public long Id { get; private set; }
        public long UserId { get; private set; }
        public int SongId { get; private set; }

        // 어떤 채보로 시작했는지. 시작 시점에 고정되고 complete는 이 값을 기준으로 검증한다.
        // 클라가 complete에서 보내오는 값을 믿으면 6키 HARD를 플레이하고 4키 EASY의 노트 수로
        // 검증받는 식의 우회가 가능해지므로, 두 값은 세션에 박아둔다.
        public int KeyMode { get; private set; }
        public SongDifficulty Difficulty { get; private set; }

        // 클라 세션 식별자
        public Guid SessionToken {  get; private set; }

        // 보상 수령 여부
        public bool RewardClaimed { get; private set; }
        public DateTime StartedAt { get; private set; }
        public DateTime ExpiresAt { get; private set; }

        private PlaySession() { }

        public static PlaySession Create(
            long userId,
            int songId,
            int keyMode,
            SongDifficulty difficulty,
            DateTime expiresAt
            )
        {
            return new PlaySession 
            { 
                UserId = userId,
                SongId = songId,
                KeyMode = keyMode,
                Difficulty = difficulty,
                SessionToken = Guid.NewGuid(),
                RewardClaimed = false,
                StartedAt = DateTime.UtcNow,
                ExpiresAt = expiresAt,
            };
        }

        // 보상 수령 처리 - complete 에서 호출
        public void ClaimReward()
        {
            if (RewardClaimed)
            {
                throw new InvalidOperationException("이미 수령된 보상입니다.");
            }

            RewardClaimed = true;
        }

        // 만료 여부
        public bool IsExpired(DateTime nowUtc) 
        {
            return nowUtc > ExpiresAt; 
        }
    }
}
