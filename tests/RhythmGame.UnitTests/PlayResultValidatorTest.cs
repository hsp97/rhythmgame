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
            Assert.False(r.IsValid);
            Assert.Equal("summary_mismatch", r.Reason);
        }

        [Theory]
        [InlineData(-1, 0, 0, 0, 0)]   // perfect 음수
        [InlineData(0, 0, 0, 0, -1)]   // maxCombo 음수
        public void CannotAccessMinus(int p, int g, int gd, int m, int mc)
        {
            var r = test.Validate(p, g, gd, m, mc, noteCount: 100);
            Assert.False(r.IsValid);
            Assert.Equal("cannot_access_minus", r.Reason);
        }

        [Fact]
        public void MaxComboVverCount()
        {
            var r = test.Validate(100, 0, 0, 0, maxCombo: 101, noteCount: 100);
            // 합 100==100(통과) → maxCombo 101 > 100 → overcount
            Assert.False(r.IsValid);
            Assert.Equal("overcount_note_count", r.Reason);
        }
    }
}
