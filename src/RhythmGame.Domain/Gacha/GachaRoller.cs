using RhythmGame.Domain.Entities;

namespace RhythmGame.Domain.Gacha
{
    public class GachaRoller
    {
        private readonly Random _random;

        public GachaRoller(Random random)
        {
            _random = random;
        }

        // 후보 중 한 곡 뽑기 (등급 → 곡 순서)
        public GachaCandidate Pick(IReadOnlyCollection<GachaCandidate> candidates)
        {
            if (candidates.Count == 0)
            {
                throw new InvalidOperationException("뽑기 후보 곡 없음");
            }

            var rarity = RollRarity(candidates.Select(c => c.Rarity).ToHashSet());
            var sameRarity = candidates.Where(c => c.Rarity == rarity).ToList();

            return sameRarity[_random.Next(sameRarity.Count)];
        }

        // 후보가 남아 있는 등급끼리 가중치 비율대로 추첨한다.
        // 모든 등급이 남아 있으면 GachaConst의 확률 그대로다.
        private SongRarity RollRarity(IReadOnlySet<SongRarity> available)
        {
            var weights = GachaConst.RarityWeights.Where(w => available.Contains(w.Key)).ToList();
            var roll = _random.Next(1, weights.Sum(w => w.Value) + 1);

            var section = 0;
            foreach (var (rarity, weight) in weights)
            {
                section += weight;
                if (roll <= section)
                {
                    return rarity;
                }
            }

            throw new InvalidOperationException("가중치가 설정되지 않은 등급");
        }
    }
}
