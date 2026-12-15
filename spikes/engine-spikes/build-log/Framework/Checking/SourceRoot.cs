using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Umpire.Spike.Checking;

public static class SourceRoot {
    public static string Of(IReadOnlyList<string> projects) {
        var folders = projects.Select(project => Path.GetDirectoryName(project)!.Split(Path.DirectorySeparatorChar)).ToList();
        var common = folders[0].TakeWhile((part, i) => folders.All(folder => folder.Length > i && folder[i] == part));
        return string.Join(Path.DirectorySeparatorChar, common);
    }
}
