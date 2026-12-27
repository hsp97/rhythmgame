using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.UnitTests
{
    internal sealed class FixedRandom : Random
    {
        private readonly int _next;      // Next(min,max) 반환값 (RollRarity용)
        private readonly int _nextMax;   // Next(max)     반환값 (PickSongId 인덱스용)
        public FixedRandom(int next, int nextMax = 0) { _next = next; _nextMax = nextMax; }
        public int LastMaxValue { get; private set; }   // Next(min,max)에 넘어온 상한
        public override int Next(int minValue, int maxValue) { LastMaxValue = maxValue; return _next; }
        public override int Next(int maxValue) => _nextMax;
    }
}
