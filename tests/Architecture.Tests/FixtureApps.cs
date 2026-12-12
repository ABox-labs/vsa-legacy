using Tests.Shared;

namespace EngineCore.Tests;

using Facts.Domain.Shared;
using Facts.Infrastructure;
using Model.Infrastructure;
using Model.Slices.CheckBlock;
using Model.Slices.ExportModel;
using Operations.Domain.Shared;
using StateHelpers;
using Umpire.Architecture;
using Umpire.CheckModel;
using Umpire.CheckModel.Export;
using Umpire.Config;
using Umpire.IO;
using Model = Umpire.CheckModel;
using Finding = Operations.Domain.Shared.Finding;
using FolderAlias = Umpire.Architecture.FolderAlias;
using Definition = Umpire.Architecture.Definition;

static class FixtureApps {
    public static readonly string Root = Repo.Path("tests", "Fixtures", "Architecture");

    static readonly Lazy<CheckedApp> GoodMap = new(() => Load(new GoodDefinition(), Block("GoodApp")));
    static readonly Lazy<CheckedApp> BadMap = new(() => Load(new BadDefinition(), Block("BadApp")));

    public static CheckedApp Good => GoodMap.Value;

    public static CheckedApp Bad => BadMap.Value;

    public static string Block(string app) => Path.Combine(Root, app);

    public static CheckedApp Load(
        Definition definition, string blockFolder, ReadOptions? options = null, IReadOnlyList<FolderAlias>? aliases = null,
        IEnumerable<KeyValuePair<string, string>>? config = null) {
        var resolved = new ResolvedDefinition(definition);
        var state = new StateBlock(blockFolder) { Bridge = TypeChains.Of(resolved) };
        var facts = new StateLayout(Path.Combine(blockFolder, RootConfig.DefaultStatePath)).Facts;
        Directory.CreateDirectory(state.Layout.Facts);
        var projects = new List<string>();
        foreach (var factsFile in Directory.GetFiles(facts, "*" + StateLayout.FactsExtension)) {
            File.Copy(factsFile, Path.Combine(state.Layout.Facts, Path.GetFileName(factsFile)));
            projects.Add(Path.GetFileName(factsFile)[..^StateLayout.FactsExtension.Length]);
        }
        DefinitionFile.Write(definition, state.Layout);
        var file = UmpireConfig.Find(blockFolder);
        var configured = FolderAliasConfig.Of(file, blockFolder);
        var checkConfig = Model.CheckConfig.Of(ReportMode.Error) with {
            Severities = Model.StateModel.Severities(config ?? file.Values()),
            FolderAliases = [.. configured.Aliases.Concat(aliases ?? []).Select(a => new Model.FolderAlias(a.Folder, a.As))],
            IgnoredFolders = options?.IgnoredFolders ?? [],
            Inputs = Model.StateModel.Config(new Model.StateInput(blockFolder), blockFolder, state.Files).Inputs,
        };
        var input = new Model.StateInput(blockFolder) {
            Mode = ReportMode.Error,
            Projects = projects,
            Config = checkConfig,
            Selected = definition.GetType().FullName,
        };
        var setup = ExportModelHandler.Setup(options?.References ?? [], checkConfig, configured.BadKeys).ToList();
        return new CheckedApp(state, input, projects, setup);
    }

    public static string Line(Finding finding) {
        var file = PathText.SlashOf(Root, finding.File!);
        return $"{file}({finding.Line}): error {finding.Code}: {finding.Message}";
    }
}
