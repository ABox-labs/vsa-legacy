using System;
using System.Collections.Generic;

namespace Umpire.Spike.Facts;

public interface IFactSource {
    IReadOnlyList<TypeFact> Read(Sources sources, string output, Action<string> step);
}
