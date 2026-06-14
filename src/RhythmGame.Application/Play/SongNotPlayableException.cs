using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Application.Play
{
    public class SongNotPlayableException : Exception
    {
        public int SongId { get;}
        public SongNotPlayableException(int songId) : base($"곡 {songId} 플레이 불가") 
        {
            SongId = songId;
        } 
    }
}
