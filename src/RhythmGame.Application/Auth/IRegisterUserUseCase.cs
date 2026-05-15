namespace RhythmGame.Application.Auth
{
    // 유저 등록 인터페이스
    public interface IRegisterUserUseCase
    {
        Task<RegisterUserResponse> ExecuteAsync(RegisterUserRequest request, CancellationToken ct = default);
    }
}