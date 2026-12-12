namespace Umpire.Cli.Features.Scaffold.Slices.AddPlugin;

using Umpire.Cli.Plugins.Commands.Commands;

sealed record AddPluginResponse(int ExitCode) : ToolResponse(ExitCode);
