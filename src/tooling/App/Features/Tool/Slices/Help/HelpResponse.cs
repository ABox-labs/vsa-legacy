namespace Umpire.Cli.Features.Tool.Slices.Help;

using Umpire.Cli.Plugins.Commands.Commands;

sealed record HelpResponse(int ExitCode) : ToolResponse(ExitCode);
