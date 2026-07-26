using RhythmGame.Application.Common;

namespace RhythmGame.Application.Auth
{
    public class LoginUserUseCase
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IUnitOfWork _unitOfWork;

        public LoginUserUseCase(IUserRepository userRepository, IPasswordHasher passwordHasher, IJwtTokenGenerator jwtTokenGenerator, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator= jwtTokenGenerator;
            _unitOfWork = unitOfWork;
        }

        public async Task<LoginUserResponse> ExecuteAsync(LoginUserRequest request, CancellationToken ct = default)
        {

            var user = await _userRepository.GetByUsernameAsync(request.Username, ct) ;
            
            if (user == null)
            {
                throw new InvalidCredentialsException();
            }

            if (string.IsNullOrEmpty(user.PasswordHash))
            {
                throw new InvalidCredentialsException();
            }

            if (!_passwordHasher.Verify(request.Password, user.PasswordHash)){
                throw new InvalidCredentialsException();
            }

            // user를 이미 db에서 FirstOrDefaultAsync 로 찾았기 때문에 따로 update 문 하지않음
            // ef core 자동 추적 때문에
            // update 하는 경우는 조회 안한 데이터를 업데이트 할때만
            user.MarkLogin();
            await _unitOfWork.SaveChangesAsync(ct);

            var (token, expiresAt) = _jwtTokenGenerator.Generate(user);

            return new LoginUserResponse(
                AccessToken: token,
                ExpireAtUtc: expiresAt,
                Username: user.Username
                );
                 
        }
    }
}