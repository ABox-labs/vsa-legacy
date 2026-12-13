namespace Umpire.Cli.Features.Scaffold.Slices.AddRequest;

using Umpire.Cli.Plugins.Commands.Commands;

sealed record AddRequestResponse(int ExitCode) : ToolResponse(ExitCode);
