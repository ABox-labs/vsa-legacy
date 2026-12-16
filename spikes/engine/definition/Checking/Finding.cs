using System;

namespace Umpire.Spike.Checking;

public sealed record Finding(string Type, string Path, int Line, string Message) {
    public override string ToString() => $"{Path}({Line}): {Type} {Message}";
}
