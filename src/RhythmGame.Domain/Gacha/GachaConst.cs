
using RhythmGame.Domain.Entities;

namespace RhythmGame.Domain.Gacha
{
    public static class GachaConst
    {
        // 1회 가챠 비용
        public const int PullCost = 100;

        // 확률
        public static readonly IReadOnlyDictionary<SongRarity, int> RarityWeights = new Dictionary<SongRarity, int> {
            { SongRarity.R, 70},
            { SongRarity.SR, 25},
            { SongRarity.SSR, 5},
        };

        /// 환불 코인
        public static readonly IReadOnlyDictionary<SongRarity, int> DuplicateRefund =
            new Dictionary<SongRarity, int>
            {
            { SongRarity.R,   30  },
            { SongRarity.SR,  100 },
            { SongRarity.SSR, 300 }
            };
    }
    
    

}