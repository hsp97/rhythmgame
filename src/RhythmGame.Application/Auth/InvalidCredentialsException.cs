namespace RhythmGame.Application.Auth
{
    public class InvalidCredentialsException : Exception
    {
        public InvalidCredentialsException() : base("Invalid username or password") { } 
    }
}