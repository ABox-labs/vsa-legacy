namespace Umpire.Cli.Features.Checks.Slices.Check;

using Umpire.Cli.Plugins.Commands.Commands;

sealed record CheckResponse(int ExitCode) : ToolResponse(ExitCode);
