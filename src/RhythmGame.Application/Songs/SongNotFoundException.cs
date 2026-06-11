namespace RhythmGame.Application.Songs;

public class SongNotFoundException : Exception
{
    public int SongId { get; }
    public SongNotFoundException(int songId) : base($"Song {songId} not found.")
    { 
      SongId = songId; 
    }
}