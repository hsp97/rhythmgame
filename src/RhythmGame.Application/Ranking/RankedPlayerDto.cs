namespace RhythmGame.Application.Ranking
{
    // 클라에 주는 랭킹 한 줄 (닉네임 포함)
    public record RankedPlayerDto(long UserId, string DisplayName, long Rank, int Score);
}