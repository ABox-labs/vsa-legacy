using System;

namespace SampleApp.Shared;

public sealed class Clock {
    public DateTime Now() => DateTime.UtcNow;
}
