using RhythmGame.Domain.Play;
using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.UnitTests
{
    public class PlayResultEvaluatorTests
    {
        private readonly PlayResultEvaluator test = new();

        // 올 퍼펙 체크
        [Fact]
        public void AllPerfect()
        {
            Assert.Equal(PlayConst.RewardAllPerfect, test.Evaluate(100, 0, 0, 0, 100).RewardCoin);
        }

        // 풀 콤보 체크
        [Fact]
        public void FullCombo()
        {
            Assert.Equal(PlayConst.RewardFullCombo, test.Evaluate(80, 20, 0, 0, 100).RewardCoin);
        }

        // 클리어 체크
        [Theory]
        [InlineData(60, 40)]
        [InlineData(50, 50)]
        public void ClearCheck(int perfect, int miss)
        {
            Assert.Equal(PlayConst.RewardClear, test.Evaluate(perfect, 0, 0, miss, 100).RewardCoin);
        }

        // 실패 체크
        [Fact]
        public void FailCheck()
        {
            Assert.Equal(PlayConst.RewardFail, test.Evaluate(40, 0, 0, 60, 100).RewardCoin);
        }
    }
}
