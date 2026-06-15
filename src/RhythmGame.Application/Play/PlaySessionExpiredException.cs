namespace RhythmGame.Application.Play
{
    public class PlaySessionExpiredException : Exception
    {
        public PlaySessionExpiredException() : base("세션 만료") { }
    }
}