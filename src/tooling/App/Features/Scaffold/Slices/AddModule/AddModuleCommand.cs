namespace Umpire.Cli.Features.Scaffold.Slices.AddModule;

using Umpire.Cli.Plugins.Commands.Commands;
using Umpire.Cli.Plugins.Commands.Domain.Shared;

sealed record AddModuleCommand(string Name)
    : IToolCommand<AddModuleCommand, AddModuleResponse> {
    public static CommandForm Form { get; } = new(
        ["add", "module"],
        "Adds a module with all layers and a starter page.",
        3) { TakesName = true };
}
