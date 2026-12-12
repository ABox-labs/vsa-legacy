namespace Umpire.Cli.Features.Scaffold.Slices.AddPack;

using Umpire.Cli.Plugins.Commands.Commands;

sealed record AddPackResponse(int ExitCode) : ToolResponse(ExitCode);
