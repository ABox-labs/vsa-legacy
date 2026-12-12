namespace Umpire.Cli.Features.Tool.Slices.Version;

using Umpire.Cli.Plugins.Commands.Commands;
using Umpire.Cli.Plugins.Commands.Domain.Shared;

sealed record VersionCommand : IToolCommand<VersionCommand, VersionResponse> {
    public static CommandForm Form { get; } =
        new(["version"], "Shows the version of the tool.", 12) { ExactLine = ["--version"] };
}
