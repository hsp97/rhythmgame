using RhythmGame.Domain.Entities;
using RhythmGame.Domain.Gacha;
using Xunit;

namespace RhythmGame.UnitTests;

public class GachaRollerTests
{
    private static readonly GachaCandidate R = new(10, SongRarity.R);
    private static readonly GachaCandidate SR1 = new(20, SongRarity.SR);
    private static readonly GachaCandidate SR2 = new(21, SongRarity.SR);
    private static readonly GachaCandidate SSR = new(30, SongRarity.SSR);

    [Theory]
    [InlineData(1, SongRarity.R)]     // R  = 1~50
    [InlineData(50, SongRarity.R)]
    [InlineData(51, SongRarity.SR)]   // SR = 51~80
    [InlineData(80, SongRarity.SR)]
    [InlineData(81, SongRarity.SSR)]  // SSR= 81~100
    [InlineData(100, SongRarity.SSR)]
    public void Pick_AllRarities_UsesBaseWeights(int roll, SongRarity expected)
    {
        var roller = new GachaRoller(new FixedRandom(roll));
        Assert.Equal(expected, roller.Pick(new[] { R, SR1, SSR }).Rarity);
    }

    [Theory]
    [InlineData(1, SongRarity.SR)]    // R을 다 모으면 SR 30 : SSR 20
    [InlineData(30, SongRarity.SR)]
    [InlineData(31, SongRarity.SSR)]
    [InlineData(50, SongRarity.SSR)]
    public void Pick_RarityExhausted_KeepsRemainingRatio(int roll, SongRarity expected)
    {
        var random = new FixedRandom(roll);
        Assert.Equal(expected, new GachaRoller(random).Pick(new[] { SR1, SSR }).Rarity);
        Assert.Equal(51, random.LastMaxValue);   // 1~50 범위에서 추첨 (상한은 미포함)
    }

    [Fact]
    public void Pick_Empty()
    {
        var roller = new GachaRoller(new FixedRandom(1));
        Assert.Throws<InvalidOperationException>(() => roller.Pick(Array.Empty<GachaCandidate>()));
    }

    [Fact]
    public void Pick_SelectsSongByIndexWithinRarity()
    {
        // SR 구간 + 인덱스 1
        var roller = new GachaRoller(new FixedRandom(51, 1));
        Assert.Equal(SR2, roller.Pick(new[] { R, SR1, SR2, SSR }));
    }
}
