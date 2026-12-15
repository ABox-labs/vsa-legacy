using System;
using System.Diagnostics;

namespace Umpire.Spike.Runner;

public sealed class StepClock {
    readonly Stopwatch clock = Stopwatch.StartNew();

    public void Mark(string step) {
        Console.WriteLine($"  {step,-12} {clock.ElapsedMilliseconds,6} ms");
        clock.Restart();
    }
}
