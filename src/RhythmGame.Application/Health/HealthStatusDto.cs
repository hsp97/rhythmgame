using System;
using System.Collections.Generic;
using System.Text;

namespace RhythmGame.Application.Health
{
    public record HealthStatusDto(
        string Status,
        string Database,
        DateTime ServerTimeUtc
        );
}
