namespace Jobs.Slices.CheckJob;

using Operations.Commands;
using Operations.Domain.Shared;

public sealed record CheckJobCommand(
    string Project,
    string Bin,
    string Block = "",
    ReportMode? Mode = null,
    string Skip = "",
    bool FailFast = false,
    string References = "",
    string IgnoredFolders = "",
    bool? ProjectChecks = null,
    bool Model = false,
    string State = "",
    string Findings = "",
    string LibraryRoot = "",
    string Definitions = "")
    : JobCommand<CheckJobReport>(
        Project, Bin, Block, Mode, Skip, FailFast, References, IgnoredFolders, ProjectChecks, State, LibraryRoot,
        Definitions) {
    public static string Name => "check";
}
