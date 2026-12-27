using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Application.Gacha
{
    public class GachaPoolEmptyException : Exception
    {
        public GachaPoolEmptyException() : base("새로 뽑을 수 있는 곡이 없습니다.") { }
    }
}
