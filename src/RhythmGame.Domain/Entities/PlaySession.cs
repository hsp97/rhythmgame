namespace RhythmGame.Domain.Entities
{
    public class PlaySession
    {
        public long Id { get; private set; }
        public long UserId { get; private set; }
        public int SongId { get; private set; }
        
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
            DateTime expiresAt
            )
        {
            return new PlaySession 
            { 
                UserId = userId,
                SongId = songId,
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
