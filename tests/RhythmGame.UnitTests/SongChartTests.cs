using RhythmGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.UnitTests
{
    public class SongChartTests
    {
        [Theory]
        [InlineData(5)]
        [InlineData(0)]
        [InlineData(8)]
        public void KeyModeExcept(int keyMode)
        {
            // 키모드는 4 / 6 만 허용
            Assert.Throws<ArgumentOutOfRangeException>(
                () => SongChart.Create(1, keyMode, SongDifficulty.Normal, 5, 500, "h"));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(16)]
        [InlineData(-1)]
        public void LevelOutOfRangeExcept(int level)
        {
            // 레벨 범위 밖
            Assert.Throws<ArgumentOutOfRangeException>(
                () => SongChart.Create(1, 6, SongDifficulty.Normal, level, 500, "h"));
        }

        [Theory]
        [InlineData(SongChart.MinLevel)]
        [InlineData(SongChart.MaxLevel)]
        public void LevelBoundaryOk(int level)
        {
            // 경계값은 통과
            var c = SongChart.Create(1, 6, SongDifficulty.Normal, level, 500, "h");
            Assert.Equal(level, c.Level);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void NoteCountExcept(int noteCount)
        {
            // 노트 수 0 이하 오류
            Assert.Throws<ArgumentOutOfRangeException>(
                () => SongChart.Create(1, 6, SongDifficulty.Normal, 5, noteCount, "h"));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void ChartHashExcept(string hash)
        {
            // 해시 비면 오류
            Assert.Throws<ArgumentException>(
                () => SongChart.Create(1, 6, SongDifficulty.Normal, 5, 500, hash));
        }

        [Fact]
        public void FindChartMiss()
        {
            // 없는 조합은 null — 4키 Hard 채보가 없는 곡을 4키 Hard로 시작하려는 경우
            var song = Song.Create("t", 120, 100000, true, SongRarity.R, true);
            Assert.Null(song.FindChart(4, SongDifficulty.Hard));
        }
    }
}