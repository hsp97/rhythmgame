using RhythmGame.Domain.Play;
using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.UnitTests
{
    public class PlayResultValidatorTest
    {
        private readonly PlayResultValidator test = new();

        // 판정 합 일치
        [Fact]
        public void SumResultIsEqual()
        {
            var r = test.Validate(perfect: 90, great: 5, good: 3, miss: 2, maxCombo: 95, noteCount:100);
            Assert.True(r.IsValid);
            Assert.Null(r.Reason);
        }

        // 판정 합 불일치
        [Fact]
        public void SumResultIsNotEqual()
        {
            var r = test.Validate(perfect: 100, great: 5, good: 3, miss: 2, maxCombo: 95, noteCount: 100);
            Assert.True(r.IsValid);
            Assert.Null(r.Reason);
        }


    }
}
