namespace RhythmGame.Domain.Play
{
    public record PlayEvaluation(int ScoreValue, int RewardCoin);

    // 등급 계산식
    public class PlayResultEvaluator
    {
        public PlayEvaluation Evaluate(int perfect, int great, int good, int miss, int noteCount)
        {
            int score = perfect * PlayConst.PerfectScore + great * PlayConst.GreatScore + good * PlayConst.GoodScore;

            double missRatio = (double)miss / noteCount;    // 나눗셈 시 소수점이 남아야하기 때문에 miss는 double로 형변환

            int reward;

            if(missRatio > PlayConst.ClearFailMissRatio)
            {
                reward = PlayConst.RewardFail;
            }
            else if (great == 0 && good == 0 && miss == 0)
            {
                reward = PlayConst.RewardAllPerfect;
            }
            else if(miss == 0)
            {
                reward = PlayConst.RewardFullCombo;
            }
            else
            {
                reward = PlayConst.RewardClear;
            }

            return new PlayEvaluation(score, reward);
        }
    }
}
