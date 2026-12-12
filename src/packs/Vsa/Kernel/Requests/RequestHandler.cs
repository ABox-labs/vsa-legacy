namespace Umpire.Vsa.Requests;

using Umpire.Markers;
using Umpire.Messages.Contracts;

[AutoRegister]
public abstract class RequestHandler<TRequest, TResult> : IHandler<TRequest, TResult>
    where TRequest : class, IRequest<TResult> {
    public TriggerScope? Scope => TriggerScope.EachPublish;

    public virtual int Priority => 0;

    public abstract Task<Result<TResult>> HandleAsync(IEnvelope<TRequest> envelope);
}
