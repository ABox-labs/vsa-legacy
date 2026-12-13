namespace Umpire.Cli.Features.Scaffold.Slices.AddCommand;

using Umpire.Cli.Features.Scaffold.Domain;
using Umpire.Cli.Plugins.Commands.Commands;

sealed class AddCommandHandler : ToolHandler<AddCommandCommand, AddCommandResponse> {
    protected override Task<AddCommandResponse> Run(AddCommandCommand request, CancellationToken ct) =>
        Task.FromResult(new AddCommandResponse(AddFiles.Run(
            AddKind.Command, request.Name, request.Module, AddCommandCommand.MissingModule)));
}
