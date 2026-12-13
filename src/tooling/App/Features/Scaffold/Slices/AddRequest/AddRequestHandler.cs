namespace Umpire.Cli.Features.Scaffold.Slices.AddRequest;

using Umpire.Cli.Features.Scaffold.Domain;
using Umpire.Cli.Plugins.Commands.Commands;

sealed class AddRequestHandler : ToolHandler<AddRequestCommand, AddRequestResponse> {
    protected override Task<AddRequestResponse> Run(AddRequestCommand request, CancellationToken ct) =>
        Task.FromResult(new AddRequestResponse(AddFiles.Run(
            AddKind.Request, request.Name, request.Module, AddRequestCommand.MissingModule)));
}
