namespace Umpire.Cli.Features.Checks.Slices.Check;

using Umpire.Cli.Plugins.Commands.Commands;
using Umpire.Cli.Plugins.Commands.Domain.Shared;

sealed record CheckCommand(string? Configuration, string? Mode)
    : IToolCommand<CheckCommand, CheckResponse>, IChildProcessCommand<CheckResponse> {
    public static readonly CommandOption ConfigurationOption = new(["-c", "--configuration"], "Debug|Release");
    public static readonly CommandOption ModeOption = new(["--mode"], "Warn|Error");

    public static CommandForm Form { get; } = new(
        ["check"],
        "Builds the app and checks it with the rule engine of the app (the version of its Umpire.Engine package).",
        9) { Options = [ConfigurationOption, ModeOption] };
}
