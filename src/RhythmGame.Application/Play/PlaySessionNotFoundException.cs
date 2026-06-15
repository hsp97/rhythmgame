namespace RhythmGame.Application.Play
{
    public class PlaySessionNotFoundException : Exception
    {
        public PlaySessionNotFoundException() : base("플레이중인 세션 없음") { }
    }
}