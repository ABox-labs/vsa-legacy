namespace Umpire.Vsa.Commands;

using Umpire.Markers;
using Umpire.Messages.Contracts;

[AutoRegister]
public abstract class CommandHandler<TCommand, TResponse> : IHandler<TCommand, TResponse>
    where TCommand : class, ICommand<TResponse>
    where TResponse : IResponse {
    public TriggerScope? Scope => TriggerScope.EachPublish;

    public virtual int Priority => 0;

    public abstract Task<Result<TResponse>> HandleAsync(IEnvelope<TCommand> envelope);
}
