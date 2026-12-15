using System.Collections.Generic;

namespace Umpire.Spike.Facts;

public sealed record Sources(string Entry, IReadOnlyList<string> Projects, string Root);
