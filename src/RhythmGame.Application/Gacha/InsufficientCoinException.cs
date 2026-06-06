namespace RhythmGame.Application.Gacha;

// 가챠 비용보다 잔액이 부족할 때
public class InsufficientCoinException : Exception
{
    public int Required { get; }
    public int Current { get; }

    public InsufficientCoinException(int required, int current)
        : base($"코인 부족. 필요: {required}, 현재: {current}.")
    {
        Required = required;
        Current = current;
    }
}