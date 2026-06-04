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

        // 뽑기
        public SongRarity RollRarity()
        {
            var roll = _random.Next(1, 101);

            // 가중치 구간
            // 1~70, 71~95, 96~100
            var section = 0;
            foreach (var (name, weigth) in GachaConst.RarityWeights) 
            {
                section += weigth;
                if(roll <= section)
                {
                    return name;    // 등급 이름 return
                }
            }

            // 이론상 못 옴
            return SongRarity.R;
        }

        public int PickSongId(IReadOnlyList<int> songIds)
        { 
            if(songIds.Count == 0)
            {
                throw new InvalidOperationException("해당 등급에 더 이상 유효곡 없음");
            }

            return songIds[_random.Next(songIds.Count)];
        }



    }
}