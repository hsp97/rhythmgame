namespace RhythmGame.Application.Common
{
    // HttpContext 는 api계층에만 존재
    // interface는 application 안에, 구현은 api에 
    public interface ICurrentUserService
    {
        long? UserId { get; }

        string? Username { get; }

        bool IsAuthenticated { get; }
    }
}