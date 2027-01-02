using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RhythmGame.Application.Auth;
using RhythmGame.Application.Common;
using RhythmGame.Application.Gacha;
using RhythmGame.Application.Inventorys;
using RhythmGame.Application.Play;
using RhythmGame.Application.Ranking;
using RhythmGame.Application.Songs;
using RhythmGame.Application.Wallets;
using RhythmGame.Infrastructure.Persistence;
using RhythmGame.Infrastructure.Ranking;
using RhythmGame.Infrastructure.RateLimiting;
using RhythmGame.Infrastructure.Security;
using StackExchange.Redis;

namespace RhythmGame.Infrastructure
{
    public static class DependencyInjection
    {
        // this : 확장 메서드 호출, 인스턴스 없이 함수 호출 가능
        // ex) 기존 DependencyInjection.AddInfrastructure -> AddInfrastructure 으로 호출
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var conn = configuration.GetConnectionString("Postgres") ?? throw new InvalidOperationException("postgres 연결 실패");

            // DB 연결
            services.AddDbContext<RhythmGameDbContext>(options => options.UseNpgsql(conn));

            services.AddScoped<IUserRepository, UserRepository>();

            // Unit of Work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
            services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

            services.AddScoped<ISongRepository, SongRepository>();
            services.AddScoped<IWalletRepository, WalletRepository>();
            services.AddScoped<IInventoryRepository, InventoryRepository>();
            services.AddScoped<IGachaRepository, GachaRepository>();

            services.AddScoped<IPlayRepository, PlayRepository>();
            // 경기 확정 작업과 복귀 조회마다 해당 범위의 DB 컨텍스트를 사용한다.
            services.AddScoped<RhythmGame.Application.Pvp.IDuelResultStore, DuelResultStore>();
            
            // JWT 옵션 등록 (appsetting.json)
            services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

            // 구글 로그인 옵션 등록 (appsetting.json)
            services.Configure<GoogleAuthOptions>(configuration.GetSection(GoogleAuthOptions.SectionName));
            // 검증기 등록
            services.AddSingleton<IGoogleTokenVerifier, GoogleTokenVerifier>();

            // redis 설정
            var redisConn = configuration["Redis"] ?? "localhost:6379";
            // thread-safe ( 동시 요청해도 안전하게 처리 ) => 수명 설정을 scoped 로 하지 않아도 됨
            services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConn));

            services.AddScoped<IRankingService, RedisRankingService>();
            services.AddSingleton<IRateLimiter, RedisRateLimiter>();

            

            return services;
        }
    }
}
