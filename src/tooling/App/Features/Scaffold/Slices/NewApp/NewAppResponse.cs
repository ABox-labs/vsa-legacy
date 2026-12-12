namespace Umpire.Cli.Features.Scaffold.Slices.NewApp;

using Umpire.Cli.Plugins.Commands.Commands;

sealed record NewAppResponse(int ExitCode) : ToolResponse(ExitCode);
