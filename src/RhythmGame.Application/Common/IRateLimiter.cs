using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Application.Common
{
    public interface IRateLimiter
    {
        // true 허용, false 한도초과
        Task<bool> TryAcquireAsync(string key, int limit, int windowSeconds);
    }
}
