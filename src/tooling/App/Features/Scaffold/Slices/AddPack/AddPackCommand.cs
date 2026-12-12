namespace Umpire.Cli.Features.Scaffold.Slices.AddPack;

using Umpire.Cli.Plugins.Commands.Commands;
using Umpire.Cli.Plugins.Commands.Domain.Shared;

sealed record AddPackCommand(string Name)
    : IToolCommand<AddPackCommand, AddPackResponse> {
    public static CommandForm Form { get; } = new(
        ["add", "pack"],
        "Adds a pack variant: a kernel that inherits VsaKernel, and a definition for that kernel.",
        5) { TakesName = true };
}
