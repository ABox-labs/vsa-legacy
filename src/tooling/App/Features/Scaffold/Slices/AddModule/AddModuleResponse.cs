namespace Umpire.Cli.Features.Scaffold.Slices.AddModule;

using Umpire.Cli.Plugins.Commands.Commands;

sealed record AddModuleResponse(int ExitCode) : ToolResponse(ExitCode);
