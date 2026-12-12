namespace Umpire.Cli.Plugins.Commands.Commands;

using Umpire.Messages.Contracts;

public abstract record ToolResponse(int ExitCode) : IResponse, IExitCode;
