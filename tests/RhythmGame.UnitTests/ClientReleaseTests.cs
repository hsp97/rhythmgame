using RhythmGame.Application.Common;

namespace RhythmGame.UnitTests;

// 로그인과 버전 조회가 공유하는 배포 버전의 비교 규칙을 고정한다.
public sealed class ClientReleaseTests
{
    [Theory]
    [InlineData("1.10", true)]
    [InlineData("1.9", false)]
    [InlineData("1.11", false)]
    [InlineData("1.10.0", false)]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("1.10,1.10", false)]
    public void OnlyThePublishedBuildCanLogIn(string? value, bool allowed)
    {
        var release = new ClientRelease("1.10");
        Assert.Equal("1.10", release.LatestVersion);
        Assert.Equal(allowed, release.Matches(value));
    }

    // 잘못된 설정이 로그인 허용으로 처리되지 않는지 확인한다.
    [Theory]
    [InlineData("")]
    [InlineData("release")]
    [InlineData("1.0 ")]
    public void InvalidReleaseConfigurationIsRejected(string version)
    {
        Assert.Throws<ArgumentException>(() => new ClientRelease(version));
    }
}
