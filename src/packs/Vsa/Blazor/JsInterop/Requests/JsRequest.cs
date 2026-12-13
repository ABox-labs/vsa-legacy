namespace Umpire.Vsa.Plugins.JsInterop.Requests;

using Umpire.Vsa.Requests;

public abstract record JsRequest<TResult> : IRequest<TResult> {
    public abstract string Function { get; }

    public virtual object?[] Arguments => [];
}
