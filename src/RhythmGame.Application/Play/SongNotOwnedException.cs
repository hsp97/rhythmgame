namespace RhythmGame.Application.Play
{
    public class SongNotOwnedException : Exception
    {
        public int SongId { get; }
        public SongNotOwnedException(int songId)
            : base($"곡 {songId} 없음") 
        {
            SongId = songId;
        } 
    }
}