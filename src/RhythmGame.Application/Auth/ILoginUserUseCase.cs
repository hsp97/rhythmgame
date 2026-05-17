namespace RhythmGame.Application.Auth
{
    public interface ILoginUserUseCase
    {
        Task<LoginUserResponse> ExecuteAsync(LoginUserRequest request, CancellationToken ct);
    }
}