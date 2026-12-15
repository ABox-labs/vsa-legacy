using System.Collections.Generic;

namespace Umpire.Spike.Facts;

public sealed record TypeFact(string Key, string Name, string Assembly, string Path, IReadOnlyList<string> Bases, IReadOnlyList<Use> Uses);
