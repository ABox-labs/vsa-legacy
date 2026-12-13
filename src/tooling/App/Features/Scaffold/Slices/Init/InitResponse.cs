namespace Umpire.Cli.Features.Scaffold.Slices.Init;

using Umpire.Cli.Plugins.Commands.Commands;

sealed record InitResponse(int ExitCode) : ToolResponse(ExitCode);
