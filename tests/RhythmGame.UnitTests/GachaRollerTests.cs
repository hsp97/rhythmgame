using RhythmGame.Domain.Entities;
using RhythmGame.Domain.Gacha;
using Xunit;

namespace RhythmGame.UnitTests;

public class GachaRollerTests
{
    [Theory]
    [InlineData(1, SongRarity.R)]     // R  = 1~50
    [InlineData(50, SongRarity.R)]
    [InlineData(51, SongRarity.SR)]   // SR = 51~80
    [InlineData(80, SongRarity.SR)]
    [InlineData(81, SongRarity.SSR)]  // SSR= 81~100
    [InlineData(100, SongRarity.SSR)]
    public void RollRarity(int roll, SongRarity expected)
    {
        // 가챠 구간 테스트
        var roller = new GachaRoller(new FixedRandom(roll));
        Assert.Equal(expected, roller.RollRarity());
    }

    [Fact]
    public void PickSongId_Empty_List()
    {
        // 빈 리스트 테스트
        var roller = new GachaRoller(new FixedRandom(0));
        Assert.Throws<InvalidOperationException>(() => roller.PickSongId(Array.Empty<int>()));
    }

    [Fact]
    public void PickSongId_SongSelect_Index()
    {
        // 인덱스로 곡 선택
        var roller = new GachaRoller(new FixedRandom(0, 1)); // 인덱스 1
        Assert.Equal(20, roller.PickSongId(new[] { 10, 20, 30 }));
    }
}