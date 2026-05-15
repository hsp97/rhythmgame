namespace RhythmGame.Application.Auth
{
    // 유저 이름 이미 있으면 예외처리
    public class UsernameAlreadyTakenException : Exception
    {
        public UsernameAlreadyTakenException(string username) : base($"Username '{username}' 있음") { }
    }
}

