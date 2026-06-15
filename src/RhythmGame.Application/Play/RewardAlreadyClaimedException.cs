namespace RhythmGame.Application.Play
{
    public class RewardAlreadyClaimedException : Exception
    {
        public RewardAlreadyClaimedException() : base("보상 지급 완료") { }
    }
}