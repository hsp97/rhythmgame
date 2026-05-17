namespace RhythmGame.Application.Users
{
    public record UserProfileDto(
        long Id,
        string Username,
        DateTime CreatedAT,
        DateTime? LastLoginAt
        );
}