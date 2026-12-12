namespace Umpire.Cli.Features.Scaffold.Slices.AddRequest;

using Umpire.Cli.Plugins.Commands.Commands;
using Umpire.Cli.Plugins.Commands.Domain.Shared;

sealed record AddRequestCommand(string Name, string? Module)
    : IToolCommand<AddRequestCommand, AddRequestResponse> {
    public static readonly CommandOption ModuleOption = new(["-m", "--module"], "Module", Required: true);

    public static CommandForm Form { get; } = new(
        ["add", "request"],
        "Adds a request, its result and its handler.",
        7) {
        TakesName = true,
        Options = [ModuleOption],
    };

    public static string MissingModule => Form.Missing(ModuleOption);
}
