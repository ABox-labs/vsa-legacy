using System;

namespace Umpire.Spike.Tool;

public static class Usage {
    public static int Print() {
        Console.Error.WriteLine("Usage: umpire check <rules project>");
        return 2;
    }
}
