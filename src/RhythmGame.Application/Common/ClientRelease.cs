namespace RhythmGame.Application.Common;

// 버전 조회와 로그인 검사가 한 서버에서 항상 같은 배포 버전을 사용한다.
public sealed class ClientRelease
{
    public const string VersionHeader = "X-Client-Version";
    public string LatestVersion { get; }

    public ClientRelease(string version)
    {
        // 잘못된 배포 설정으로 모든 사용자의 로그인이 거부되는 상황을 시작 시점에 감지한다.
        if (!Version.TryParse(version, out var parsed) || parsed.ToString() != version)
        {
            throw new ArgumentException("ClientVersion:Latest에 1.0, 1.2.3 같은 숫자 버전을 지정하세요.", nameof(version));
        }
        LatestVersion = version;
    }

    // 버전 헤더가 없는 기존 빌드도 차단한다. Unity의 버전 표기와 정확히 일치해야 한다.
    public bool Matches(string? version)
    {
        return string.Equals(version, LatestVersion, StringComparison.Ordinal);
    }
}
