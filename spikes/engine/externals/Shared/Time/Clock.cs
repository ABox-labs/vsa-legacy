using System;

namespace SampleApp.Shared.Time;

public sealed class Clock {
    public DateTime Now() => DateTime.UtcNow;
}
