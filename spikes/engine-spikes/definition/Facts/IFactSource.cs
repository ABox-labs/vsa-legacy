using System;
using System.Collections.Generic;

namespace Umpire.Spike.Facts;

public interface IFactSource {
    IReadOnlyList<TypeFact> Read(IReadOnlyList<string> projects, string root, string output, Action<string> step);
}
