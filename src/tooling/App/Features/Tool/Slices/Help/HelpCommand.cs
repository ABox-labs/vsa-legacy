namespace Umpire.Cli.Features.Tool.Slices.Help;

using Umpire.Cli.Plugins.Commands.Commands;
using Umpire.Cli.Plugins.Commands.Domain.Shared;

sealed record HelpCommand(IReadOnlyList<string> Args)
    : IToolCommand<HelpCommand, HelpResponse> {
    public static CommandForm Form { get; } = new(["help"], "Shows the usage of the tool.", 0) { Listed = false };
}
