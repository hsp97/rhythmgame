namespace RhythmGame.Application.Gacha
{
    public record PityStatusDto
    (
      int Points,
      int RequiredPoints,   // 필요 포인트
      bool CanExchange
    );
}
