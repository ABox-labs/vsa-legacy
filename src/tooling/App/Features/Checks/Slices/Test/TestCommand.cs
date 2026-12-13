namespace Umpire.Cli.Features.Checks.Slices.Test;

using Umpire.Cli.Plugins.Commands.Commands;
using Umpire.Cli.Plugins.Commands.Domain.Shared;

sealed record TestCommand(string? Configuration)
    : IToolCommand<TestCommand, TestResponse>, IChildProcessCommand<TestResponse> {
    public static readonly CommandOption ConfigurationOption = new(["-c", "--configuration"], "configuration");

    public static CommandForm Form { get; } = new(
        ["test"],
        "Runs the tests of each project in the app whose name ends with .Tests. It needs no global.json.",
        8) { Options = [ConfigurationOption] };
}
