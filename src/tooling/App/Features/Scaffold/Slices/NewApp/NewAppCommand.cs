namespace Umpire.Cli.Features.Scaffold.Slices.NewApp;

using Umpire.Cli.Plugins.Commands.Commands;
using Umpire.Cli.Plugins.Commands.Domain.Shared;

sealed record NewAppCommand(string Name, IReadOnlyList<string> Source)
    : IToolCommand<NewAppCommand, NewAppResponse> {
    public static readonly CommandOption SourceOption = new(["--source"], "feed", Many: true);

    public static CommandForm Form { get; } = new(
        ["new", "app"],
        "Makes a new app in the folder <Name>. Each --source replaces the GitHub feed of the Umpire packages.",
        1) {
        TakesName = true,
        Options = [SourceOption],
    };
}
