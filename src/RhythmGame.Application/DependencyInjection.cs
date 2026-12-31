using Microsoft.Extensions.DependencyInjection;
using RhythmGame.Application.Auth;
using RhythmGame.Application.Gacha;
using RhythmGame.Application.Inventorys;
using RhythmGame.Application.Play;
using RhythmGame.Application.Ranking;
using RhythmGame.Application.Songs;
using RhythmGame.Application.Users;
using RhythmGame.Application.Wallets;
using RhythmGame.Domain.Gacha;
using RhythmGame.Domain.Play;

namespace RhythmGame.Application
{
    // Application usecase 를 DI 컨테이너에 등록
    // 객체 공유 생명주기 같은 것
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // AddSingleton 앱 시작시 1번, (캐시, 해시 등)
            // AddScoped Http 요청마다 (DB컨텍, 각 로직 별)
            // AddTransient 호출할때마다

            // 과한 인터페이스 제거
            // services.AddScoped<IRegisterUserUseCase, RegisterUserUseCase>();
            // services.AddScoped<ILoginUserUseCase, LoginUserUseCase>();
            // services.AddScoped<IGetUserProfileUseCase, GetUserProfileUseCase>();
            // services.AddScoped<IGetSongsUseCase, GetSongsUseCase>();
            // services.AddScoped<IGetWalletsUseCase, GetWalletsUseCase>();
            // services.AddScoped<IGetInventoryUseCase, GetInventoryUseCase>();

            services.AddScoped<UserAccountCreator>();
            services.AddScoped<RegisterUserUseCase>();
            services.AddScoped<LoginUserUseCase>();
            services.AddScoped<GetUserProfileUseCase>();
            services.AddScoped<GetSongsUseCase>();
            services.AddScoped<GetWalletsUseCase>();
            services.AddScoped<GetInventoryUseCase>();
            services.AddScoped<PullGachaUseCase>();
            services.AddScoped<ExchangePityUseCase>();
            services.AddScoped<GetPityStatusUseCase>();
            services.AddScoped<GetGachaHistoryUseCase>();
            services.AddScoped<StartPlaySessionUseCase>();
            services.AddScoped<CompletePlaySessionUseCase>();
            services.AddScoped<GetClearRecordsUseCase>();
            services.AddScoped<GoogleLoginUseCase>();
            services.AddScoped<GetRankingUseCase>();

            services.AddSingleton(_ => new GachaRoller(Random.Shared));         // 순수 도메인 서비스(무상태)
            services.AddSingleton(_ => new PlayResultEvaluator());
            services.AddSingleton(_ => new PlayResultValidator());

            return services;
        }
    }
}