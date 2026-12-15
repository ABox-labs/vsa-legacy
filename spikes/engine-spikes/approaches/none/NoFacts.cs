using System;
using System.Collections.Generic;
using Umpire.Spike.Facts;

namespace Umpire.Spike.None;

public sealed class NoFacts : IFactSource {
    public IReadOnlyList<TypeFact> Read(Sources sources, string output, Action<string> step) {
        step("facts");
        return [];
    }
}
