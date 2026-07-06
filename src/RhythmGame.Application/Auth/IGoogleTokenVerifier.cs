namespace RhythmGame.Application.Auth
{
    // 검증 후 뽑아낸 구글 유저 정보
    public record GoogleUserInfo(string Sub, string Email, string Name);

    public interface IGoogleTokenVerifier
    {
        Task<GoogleUserInfo> VerifyAsync(string idToken, CancellationToken ct = default);
    }
}