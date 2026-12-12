namespace Umpire.Cli.Features.Scaffold.Slices.AddPlugin;

using Umpire.Cli.Plugins.Commands.Commands;
using Umpire.Cli.Plugins.Commands.Domain.Shared;

sealed record AddPluginCommand(string Name)
    : IToolCommand<AddPluginCommand, AddPluginResponse> {
    public static CommandForm Form { get; } = new(
        ["add", "plugin"],
        "Adds a plugin module: a base of the same layers in each module.",
        4) { TakesName = true };
}
