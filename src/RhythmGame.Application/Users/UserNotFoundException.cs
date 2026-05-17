namespace RhythmGame.Application.Users;

public class UserNotFoundException : Exception
{
    public UserNotFoundException(long id)
        : base($"User with id {id} not found.") { }
}