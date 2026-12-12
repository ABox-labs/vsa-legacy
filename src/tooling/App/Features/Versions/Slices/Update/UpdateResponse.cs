namespace Umpire.Cli.Features.Versions.Slices.Update;

using Umpire.Cli.Plugins.Commands.Commands;

sealed record UpdateResponse(int ExitCode) : ToolResponse(ExitCode);
