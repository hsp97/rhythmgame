namespace RhythmGame.Application.Auth
{
    public record GoogleLoginRequest(string Code, string CodeVerifier, string RedirectUri);
}