namespace Umpire.Cli.Features.Scaffold.Slices.AddPack;

using Umpire.Cli.Features.Scaffold.Domain;
using Umpire.Cli.Plugins.Commands.Commands;

sealed class AddPackHandler : ToolHandler<AddPackCommand, AddPackResponse> {
    protected override Task<AddPackResponse> Run(AddPackCommand request, CancellationToken ct) =>
        Task.FromResult(new AddPackResponse(AddFiles.Run(
            AddKind.Pack, request.Name, null, "")));
}
