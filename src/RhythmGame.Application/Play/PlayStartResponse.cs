namespace RhythmGame.Application.Play
{
    public record PlayStartResponse
    (
        Guid SessionToken, 
        DateTime ExpiresAtUtc
    );
}