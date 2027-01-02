using RhythmGame.Domain.Play;

namespace RhythmGame.Application.Pvp;

// 각자 고른 채보의 노트 수로 정규화한다. 같은 난이도라면 4키와 6키의 상한은 같다.
public sealed record DuelChart(int SongId, int Keys, string Difficulty, int Notes, int DurationMs)
{
    public string Id => $"{SongId}:{Keys}:{Difficulty}";
    public int Ceiling => Difficulty switch
    {
        "Easy" => 900000,
        "Normal" => 950000,
        "Hard" => 1000000,
        _ => throw new ArgumentException("지원하지 않는 난이도입니다.")
    };
}

// 클라이언트가 점수나 HP를 지정할 수 없도록 서버가 노트 순서대로 판정을 누적한다.
public sealed class DuelScore(DuelChart chart)
{
    public DuelChart Chart { get; } = chart;
    public int Perfect { get; private set; }
    public int Great { get; private set; }
    public int Good { get; private set; }
    public int Miss { get; private set; }
    public int Combo { get; private set; }
    public int MaxCombo { get; private set; }
    public int Hp { get; private set; } = 100;
    public int Count => Perfect + Great + Good + Miss;
    public bool Done => Hp == 0 || Count == Chart.Notes;
    public int Score
    {
        get
        {
            long raw = (long)Perfect * PlayConst.PerfectScore + Great * PlayConst.GreatScore + Good * PlayConst.GoodScore;
            return (int)(raw * Chart.Ceiling / (Chart.Notes * (long)PlayConst.PerfectScore));
        }
    }

    // 복사본에서 전체 묶음을 검증한다. 도중에 잘못된 문자가 오면 앞부분도 반영하지 않는다.
    public DuelScore Apply(int offset, string? grades)
    {
        if (offset != Count || string.IsNullOrEmpty(grades) || grades.Length > 256)
        {
            throw new InvalidOperationException("판정 순서 또는 개수가 맞지 않습니다.");
        }

        var next = (DuelScore)MemberwiseClone();
        foreach (char grade in grades)
        {
            if (next.Done)
            {
                throw new InvalidOperationException("종료한 플레이어의 추가 판정입니다.");
            }
            switch (grade)
            {
                case 'P':
                    next.Perfect++;
                    break;
                case 'G':
                    next.Great++;
                    break;
                case 'O':
                    next.Good++;
                    break;
                case 'M':
                    next.Miss++;
                    next.Combo = 0;
                    next.Hp = Math.Max(0, next.Hp - 5);
                    continue;
                default:
                    throw new InvalidOperationException("알 수 없는 판정입니다.");
            }

            next.Combo++;
            next.MaxCombo = Math.Max(next.MaxCombo, next.Combo);
            if (next.Combo % 5 == 0)
            {
                next.Hp = Math.Min(100, next.Hp + 2);
            }
        }
        return next;
    }

    // 생존을 먼저 비교한다. 둘 다 탈락했을 때는 노트 밀도에 따른 탈락 시각으로 승부를 가르지 않는다.
    public static int Winner(DuelScore a, DuelScore b)
    {
        if (!a.Done || !b.Done)
        {
            throw new InvalidOperationException("아직 연주 중인 참가자가 있습니다.");
        }
        if (a.Hp == 0 && b.Hp == 0)
        {
            return 0;
        }
        if (a.Hp == 0 || (b.Hp > 0 && b.Score > a.Score))
        {
            return 2;
        }
        if (b.Hp == 0 || a.Score > b.Score)
        {
            return 1;
        }
        return 0;
    }
}
