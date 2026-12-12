namespace Umpire.Cli.Features.Tool.Slices.Version;

using Umpire.Cli.Plugins.Commands.Commands;

sealed record VersionResponse(int ExitCode) : ToolResponse(ExitCode);
