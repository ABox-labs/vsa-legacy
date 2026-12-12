namespace Umpire.Cli.Features.Scaffold.Slices.Init;

using Umpire.Cli.Plugins.Commands.Commands;
using Umpire.Cli.Plugins.Commands.Domain.Shared;

sealed record InitCommand(IReadOnlyList<string> Source, string? Check)
    : IToolCommand<InitCommand, InitResponse> {
    public static readonly CommandOption SourceOption = new(["--source"], "feed", Many: true);
    public static readonly CommandOption CheckOption = new(["--check"], "true");

    public static CommandForm Form { get; } = new(
        ["init"],
        "Adds the missing Umpire setup to the app in this folder. "
            + "With --check true, it shows the setup and writes nothing.",
        2) { Options = [SourceOption, CheckOption] };
}
