using Google.Apis.Auth;
using Microsoft.Extensions.Options;
using RhythmGame.Application.Auth;
using System.Text.Json;

namespace RhythmGame.Infrastructure.Security
{
    public class GoogleTokenVerifier : IGoogleTokenVerifier
    {
        private readonly GoogleAuthOptions _options;
        private static readonly HttpClient _http = new();   // Singleton이라 하나 재사용

        public GoogleTokenVerifier(IOptions<GoogleAuthOptions> options)
        {
            _options = options.Value;
        }

        public async Task<GoogleUserInfo> ExchangeCodeAsync(string code, string codeVerifier, string redirectUri, CancellationToken ct = default)
        {
            var form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["code"] = code,    // 로그인 후 구글이 발급한 auth code
                ["client_id"] = _options.ClientId,  // 클라이언트 id
                ["client_secret"] = _options.ClientSecret,  // 비밀키
                ["redirect_uri"] = redirectUri, // 로그인 후 리다이렉트 uri
                ["grant_type"] = "authorization_code",  // 토큰 요청 방식, auth code flow에서는 항상 authorization_code, refresh_token 옵션도 있음
                ["code_verifier"] = codeVerifier,   // PKCE의 핵심 값
            });

            var resp = await _http.PostAsync("https://oauth2.googleapis.com/token", form, ct);

            // json 데이터로 변환
            var json = await resp.Content.ReadAsStringAsync(ct);
            if (!resp.IsSuccessStatusCode)
                throw new InvalidGoogleTokenException();

            // 응답에서 id_token 꺼내기
            var idToken = JsonDocument.Parse(json).RootElement.GetProperty("id_token").GetString();
            if (string.IsNullOrEmpty(idToken))
                throw new InvalidGoogleTokenException();

            // id_token 검증 (audience = 내 ClientId)
            var settings = new GoogleJsonWebSignature.ValidationSettings
            {
                // 내 앱(ClientId)을 대상으로 발급된 토큰만 허용 (audience 검증)
                // google.api.auth 내부
                // public IEnumerable<string> Audience { get; set; }
                Audience = new[] { _options.ClientId }
            };
            GoogleJsonWebSignature.Payload payload;
            try
            {
                // 서명·만료·issuer(accounts.google.com)·audience 라이브러리 검증
                payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);
            }
            catch (InvalidJwtException)
            {
                throw new InvalidGoogleTokenException();
            }

            return new GoogleUserInfo(
                Sub: payload.Subject,   // 구글 고유 ID (sub 클레임)
                Email: payload.Email,
                Name: payload.Name
                );

        }

        /*
        public async Task<GoogleUserInfo> VerifyAsync(string idToken, CancellationToken ct = default)
        {
            var settings = new GoogleJsonWebSignature.ValidationSettings
            {
                // 내 앱(ClientId)을 대상으로 발급된 토큰만 허용 (audience 검증)
                Audience = new[] { _options.ClientId }
            };

            GoogleJsonWebSignature.Payload payload;

            try
            {
                // 서명·만료·issuer(accounts.google.com)·audience 라이브러리 검증
                payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);
            }
            catch(InvalidJwtException) 
            {
                throw new InvalidGoogleTokenException();
            }

            return new GoogleUserInfo(
                Sub: payload.Subject,   // 구글 고유 ID (sub 클레임)
                Email: payload.Email,
                Name: payload.Name
                );
        }
        */
    }
}