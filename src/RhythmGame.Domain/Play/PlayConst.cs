namespace RhythmGame.Domain.Play
{
    public static class PlayConst
    {
        // MISS 비율이 이 값 초과면 실패 50%
        public const double ClearFailMissRatio = 0.5;

        // 점수 가중치 (서버 산정)
        public const int PerfectScore = 300;
        public const int GreatScore = 200;
        public const int GoodScore = 100;

        // 보상 코인 (등급별)
        public const int RewardAllPerfect = 50;
        public const int RewardFullCombo = 30;
        public const int RewardClear = 10;
        public const int RewardFail = 0;
    }
}