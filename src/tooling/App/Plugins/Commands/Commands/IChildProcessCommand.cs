namespace Umpire.Cli.Plugins.Commands.Commands;

using Umpire.Messages.Contracts;

public interface IChildProcessCommand<TResponse> : ICommand<TResponse> where TResponse : IResponse;
