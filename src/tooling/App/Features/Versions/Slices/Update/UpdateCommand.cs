namespace Umpire.Cli.Features.Versions.Slices.Update;

using Umpire.Cli.Plugins.Commands.Commands;
using Umpire.Cli.Plugins.Commands.Domain.Shared;

sealed record UpdateCommand(string? Version) : IToolCommand<UpdateCommand, UpdateResponse> {
    public static readonly CommandOption VersionOption = new(["--version"], "version");

    public static CommandForm Form { get; } = new(
        ["update"],
        "Moves the Umpire packages of the app to the version of this tool, or to <version>.",
        11) { Options = [VersionOption] };
}
