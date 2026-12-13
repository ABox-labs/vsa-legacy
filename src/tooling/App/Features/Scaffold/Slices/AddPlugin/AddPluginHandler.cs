namespace Umpire.Cli.Features.Scaffold.Slices.AddPlugin;

using Umpire.Cli.Features.Scaffold.Domain;
using Umpire.Cli.Plugins.Commands.Commands;

sealed class AddPluginHandler : ToolHandler<AddPluginCommand, AddPluginResponse> {
    protected override Task<AddPluginResponse> Run(AddPluginCommand request, CancellationToken ct) =>
        Task.FromResult(new AddPluginResponse(AddFiles.Run(
            AddKind.Plugin, request.Name, null, "")));
}
