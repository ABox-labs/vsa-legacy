namespace Umpire.Cli.Features.Scaffold.Slices.AddCommand;

using Umpire.Cli.Plugins.Commands.Commands;

sealed record AddCommandResponse(int ExitCode) : ToolResponse(ExitCode);
