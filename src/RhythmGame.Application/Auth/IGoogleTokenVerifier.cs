namespace RhythmGame.Application.Auth
{
    // 검증 후 뽑아낸 구글 유저 정보
    public record GoogleUserInfo(string Sub, string Email, string Name);

    // 검증
    public interface IGoogleTokenVerifier
    {
        /*
         * 기존 idToken 검증 방식 (VerifyAsync)
         * 변경 code를 서버가 직접 Google과 교환 (ExchangeCodeAsync)
         */
        // Task<GoogleUserInfo> VerifyAsync(string idToken, CancellationToken ct = default);

        // code를 서버가 직접 Google과 교환 → 유저정보
        Task<GoogleUserInfo> ExchangeCodeAsync(string code, string codeVerifier, string redirectUri, CancellationToken ct = default);
    }
}