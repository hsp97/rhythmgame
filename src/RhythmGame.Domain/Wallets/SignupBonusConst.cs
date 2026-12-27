using RhythmGame.Domain.Gacha;

namespace RhythmGame.Domain.Wallets
{
    public static class SignupBonusConst
    {
        // 첫 가입 시 뽑기를 할 수 있는 횟수
        public const int PullCount = 2;

        // 지급 코인. 뽑기 비용이 바뀌어도 횟수가 유지되도록 비용에서 계산한다.
        public const int Coin = PullCount * GachaConst.PullCost;
    }
}
