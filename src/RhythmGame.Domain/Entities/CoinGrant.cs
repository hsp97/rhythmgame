namespace RhythmGame.Domain.Entities
{
    public enum CoinGrantReason
    {
        PlayReward = 1, // 곡 클리어 보상
        GachaRefund = 2,    // 가챠 중복 환원
        GachaSpend = 3, // 가챠 소비
        SignupBonus = 4, // 첫 가입 보너스
    }
    // coin 증감 로그
    public class CoinGrant
    {
        public long Id { get; private set; }
        public long UserId { get; private set; }
        public int Amount { get; private set; } // 코인 양
        public CoinGrantReason Reason { get; private set; } // 이유
        public long? ReferenceId { get; private set; }     // 출석, 첫 가입 보상 같은 건 지급용 ID가 없을수 있음
        public DateTime CreatedAt { get; private set; }

        private CoinGrant() { }

        public static CoinGrant Create
        (
            long userId,
            int amount,
            CoinGrantReason reason,
            long? referenceId = null
        )
        {
            return new CoinGrant
            {
                UserId = userId,
                Amount = amount,
                Reason = reason,
                ReferenceId = referenceId,
                CreatedAt = DateTime.UtcNow
            };

        }
    }
}
