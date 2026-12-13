namespace Umpire.Cli.Features.Scaffold.Slices.AddModule;

using Umpire.Cli.Features.Scaffold.Domain;
using Umpire.Cli.Plugins.Commands.Commands;

sealed class AddModuleHandler : ToolHandler<AddModuleCommand, AddModuleResponse> {
    protected override Task<AddModuleResponse> Run(AddModuleCommand request, CancellationToken ct) =>
        Task.FromResult(new AddModuleResponse(AddFiles.Run(
            AddKind.Module, request.Name, null, "")));
}
