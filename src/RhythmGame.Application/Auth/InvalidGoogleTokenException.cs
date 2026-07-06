namespace RhythmGame.Application.Auth
{
    public class InvalidGoogleTokenException : Exception
    {
        public InvalidGoogleTokenException() : base("유효하지 않은 구글 토큰입니다.") { }
    }
}