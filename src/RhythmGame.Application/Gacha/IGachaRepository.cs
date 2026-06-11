using RhythmGame.Domain.Entities;

namespace RhythmGame.Application.Gacha
{
    public interface IGachaRepository
    {
        // 가챠 결과 조회 (중복 요청 방지)
        Task<GachaPull?> GetByIdempotencyKeyAsync(long userId, string key, CancellationToken ct = default);

        // 특정 등급 곡 ID 목록
        Task<IReadOnlyList<int>> GetSongIdsByRarityAsync(SongRarity rarity, CancellationToken ct = default);

        // 유저 보유 곡 
        Task<bool> OwnsSongAsync(long userId, int songId, CancellationToken ct = default);

        // 가챠 이력 추가
        void AddGachaPull(GachaPull pull);

        // 인벤토리에 곡 추가
        void AddInventory(Inventory inventory);

        //곡 ID로 등급 조회
        Task<SongRarity> GetRarityBySongIdAsync(int songId, CancellationToken ct = default);

        // 가챠 이력 (최근순, 곡 정보 조인)
        Task<IReadOnlyList<GachaHistoryItemDto>> GetHistoryAsync(long userId, CancellationToken ct = default);

    }
}