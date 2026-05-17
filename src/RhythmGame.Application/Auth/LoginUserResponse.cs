namespace RhythmGame.Application.Auth
{
    public record LoginUserResponse(
        string AccessToken,
        DateTime ExpireAtUtc,
        string Username
        );
}