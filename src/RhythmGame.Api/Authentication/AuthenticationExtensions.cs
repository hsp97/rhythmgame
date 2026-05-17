using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Tokens.Experimental;
using RhythmGame.Infrastructure.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace RhythmGame.Api.Authentication
{
    // JWT Bearer 인증 ASP.NET core 파이프라인에 등록한다.
    public static class AuthenticationExtensions { 
        
        public static IServiceCollection AddJwtAuthentication(
            this IServiceCollection services,
            IConfiguration configuration
            )
        {
            
            
            var jwtSection = configuration.GetSection(JwtOptions.SectionName);
            var jwtOptions = jwtSection.Get<JwtOptions>() ?? throw new InvalidOperationException("Jwt configuration is missing.");

            var keyBytes = Encoding.UTF8.GetBytes( jwtOptions.SecretKey );

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    // JWT 표준 클레임명을 .NET ClaimTypes로 자동 변환하는 기본 매핑 비활성화.
                    // "sub", "unique_name" 같은 표준 이름을 그대로 쓰고 싶음.
                    options.MapInboundClaims = false;   // sub를 .NET용 URL타입 변환 못하도록

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,  // 발급자 체크
                        ValidIssuer= jwtOptions.Issuer,

                        ValidateAudience = true,    // 이 토큰이 우리 서버 API용인가
                        ValidAudience = jwtOptions.Audience,

                        ValidateIssuerSigningKey = true,    // 시크릿이 맞나
                        IssuerSigningKey = new SymmetricSecurityKey( keyBytes ),

                        ValidateLifetime = true,    // 만료시간 체크
                        ClockSkew = TimeSpan.Zero   // 서버시간 오차 허용 0, 기본값 5분
                    };
                });

            services.AddAuthorization();

            return services;
        }

    }
}