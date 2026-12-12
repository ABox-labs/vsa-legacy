namespace Umpire.Cli.Plugins.Commands.Commands;

using Umpire.Cli.Plugins.Commands.Domain.Shared;
using Umpire.Messages.Contracts;

public interface IToolCommand<TSelf, TResponse> : ICommand<TResponse>
    where TSelf : IToolCommand<TSelf, TResponse>
    where TResponse : IResponse {
    static abstract CommandForm Form { get; }
}
