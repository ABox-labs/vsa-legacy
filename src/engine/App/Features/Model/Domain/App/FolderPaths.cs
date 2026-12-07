namespace Umpire.CheckModel;

using Umpire.Config;
using Umpire.IO;

sealed class FolderPaths(string block, IReadOnlyList<FolderAlias> aliases, IReadOnlyList<string> ignored) {
    readonly IgnoredFolders ignored = RootConfig.IgnoredIn(block, ignored);

    public bool IsInBlock(string file) => BlockPath.IsUnder(block, file);

    public bool IsRead(string file) =>
        IsInBlock(file) && (aliases.Count == 0 || aliases.Any(alias => Aliased(alias, BlockPath.Of(block, file)) is not null));

    public bool IsIgnored(string file) => ignored.Contains(BlockPath.Of(block, file));

    public IReadOnlyList<string> Of(string file) {
        var relative = BlockPath.Of(block, file);
        if (!IsInBlock(file) || ignored.Contains(relative)) {
            return [];
        }
        return aliases.Count == 0 ? [relative] : [.. aliases.Select(alias => Aliased(alias, relative)).OfType<string>()];
    }

    static string? Aliased(FolderAlias alias, string relative) {
        var folder = alias.Folder.TrimEnd('/');
        if (folder.Length > 0 && !PathText.IsInSlashFolder(relative, folder)) {
            return null;
        }
        var rest = folder.Length == 0 ? relative : relative.Substring(folder.Length + 1);
        return alias.As.Length == 0 ? rest : $"{alias.As.TrimEnd('/')}/{rest}";
    }
}
