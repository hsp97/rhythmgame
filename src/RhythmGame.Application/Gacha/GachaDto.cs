using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Gacha
{
    public record GachaDto(
      int SongId,
      SongRarity Rarity,  // 등급
      bool WasDuplicate,  // 중복 여부
      int RefundedCoin, // 환불 코인
      int Balance,  // 현재 잔액
      int PityPoints  // 천장 포인트
    );
}