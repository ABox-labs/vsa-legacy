namespace Umpire.Cli.Features.Tool.Slices.Version;

using Umpire.Cli.Plugins.Commands.Domain.Shared;
using Umpire.Cli.Plugins.Commands.Commands;

sealed class VersionHandler : ToolHandler<VersionCommand, VersionResponse> {
    protected override Task<VersionResponse> Run(VersionCommand request, CancellationToken ct) {
        Console.WriteLine(ToolVersion.Current);
        return Task.FromResult(new VersionResponse(0));
    }
}
