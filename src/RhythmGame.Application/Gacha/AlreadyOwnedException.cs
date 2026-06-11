namespace RhythmGame.Application.Gacha;
public class AlreadyOwnedException : Exception
{
    public int SongId { get; }
    public AlreadyOwnedException(int songId) : base($"Song {songId} is already owned.")
    { 
      SongId = songId; 
    }
}