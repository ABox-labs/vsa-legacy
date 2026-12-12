namespace Umpire.Cli.Features.Checks.Slices.Test;

using Umpire.Cli.Plugins.Commands.Commands;

sealed record TestResponse(int ExitCode) : ToolResponse(ExitCode);
