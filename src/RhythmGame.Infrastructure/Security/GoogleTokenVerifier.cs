using Google.Apis.Auth;
using Microsoft.Extensions.Options;
using RhythmGame.Application.Auth;

namespace RhythmGame.Infrastructure.Security
{
    public class GoogleTokenVerifier : IGoogleTokenVerifier
    {
        private readonly GoogleAuthOptions _options;

        public GoogleTokenVerifier(IOptions<GoogleAuthOptions> options)
        {
            _options = options.Value;
        }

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
    }
}