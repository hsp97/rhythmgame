using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Application.Gacha
{
    public class GachaPoolEmptyException : Exception
    {
        public GachaPoolEmptyException() : base("가챠 가능한 곡이 없습니다.") { }
    }
}
