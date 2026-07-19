
using RhythmGame.Domain.Entities;

namespace RhythmGame.Domain.Gacha
{
    public static class GachaConst
    {
        // 1회 가챠 비용
        public const int PullCost = 10;

        // 확률
        public static readonly IReadOnlyDictionary<SongRarity, int> RarityWeights = new Dictionary<SongRarity, int> {
            { SongRarity.R, 50},
            { SongRarity.SR, 30},
            { SongRarity.SSR, 20},
        };

        /// 환불 코인
        public static readonly IReadOnlyDictionary<SongRarity, int> DuplicateRefund =
            new Dictionary<SongRarity, int>
            {
            { SongRarity.R,   10  },
            { SongRarity.SR,  30 },
            { SongRarity.SSR, 50 }
            };
    }
}