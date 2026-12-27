using RhythmGame.Application.Common;
using RhythmGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Application.Auth
{
    public class GoogleLoginUseCase
    {
        private readonly IGoogleTokenVerifier _googleVerifier;
        private readonly IUserRepository _userRepository;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly UserAccountCreator _accountCreator;
        private readonly IUnitOfWork _unitOfWork;

        public GoogleLoginUseCase(IGoogleTokenVerifier googleVerifier, IUserRepository userRepository, IJwtTokenGenerator jwtTokenGenerator, UserAccountCreator accountCreator, IUnitOfWork unitOfWork)
        {
            _googleVerifier = googleVerifier;
            _userRepository = userRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
            _accountCreator = accountCreator;
            _unitOfWork = unitOfWork;
        }

        public async Task<LoginUserResponse> ExecuteAsync(string code, string codeVerifier, string redirectUri, CancellationToken ct = default)
        {
            // 구글 id 토큰 검증
            var info = await _googleVerifier.ExchangeCodeAsync(code, codeVerifier, redirectUri, ct);

            // sub 유저 정보 조회
            var user = await _userRepository.GetByGoogleSubAsync(info.Sub, ct);

            // 없으면 신규 생성
            if(user == null)
            {
                string username = $"google_{info.Sub}"; // username sub로 중복 방지
                user = User.CreateGoogleUser(info.Sub, info.Email, username, info.Name);
                await _accountCreator.CreateAsync(user, ct);
            }

            // 로그인 기록
            user.MarkLogin();
            await _unitOfWork.SaveChangesAsync(ct);

            // JWT 토큰 발급
            var (token, expiresAt) = _jwtTokenGenerator.Generate(user);

            return new LoginUserResponse(AccessToken: token, ExpireAtUtc: expiresAt, Username: user.Username);
        }
    }
}
