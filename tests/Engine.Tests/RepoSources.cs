using Facts.Domain.Shared;
using Facts.Infrastructure;
using Model.Slices.ReadSources;
using Tests.Shared;
using Umpire.CheckModel;

namespace Engine.Tests;

static class RepoSources {
    static readonly string[] Parents = [
        Repo.Path("src"), Repo.Path("src", "packs"), Repo.Path("tests", "Fixtures"), Repo.Path("tests", "Fixtures", "Architecture"),
    ];

    public static BinReader Reader(string bin, ReadOptions? options = null) => new(bin, Options(options));

    public static ReadOptions Options(ReadOptions? options = null) {
        var given = options ?? ReadOptions.None;
        var projects = new Dictionary<string, ProjectSources>(StringComparer.OrdinalIgnoreCase);
        foreach (var project in Blocks().SelectMany(block => ReadSourcesHandler.Of(StateFiles.Of(block))).Concat(given.Projects)) {
            projects[project.Key] = project.Value;
        }
        return given with { Projects = projects };
    }

    static IEnumerable<string> Blocks() => Parents.SelectMany(Directory.GetDirectories)
        .Where(block => Directory.Exists(Path.Combine(block, "State", "Facts")));
}
