namespace Umpire.Vsa.Plugins.JsInterop.Requests;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Requests;
using Umpire.Vsa.Plugins.JsInterop.Requests;

public sealed class JsRequestHandler<TResult>(IServiceProvider services) : RequestHandler<JsRequest<TResult>, TResult> {
    public const string NoRuntimeCode = "js.no_runtime";
    public const string FailedCode = "js.failed";
    public const string NotReadyCode = "js.not_ready";

    public override async Task<Result<TResult>> HandleAsync(IEnvelope<JsRequest<TResult>> envelope) {
        var command = envelope.Message;
        if (services.GetService<IJSRuntime>() is not { } js) {
            return new Error(NoRuntimeCode,
                $"{command.GetType().Name} calls the JS function {command.Function}, and this host has no JS runtime. "
                + "Send JS requests only from a web app with views.");
        }
        try {
            return await InvokeAsync(js, command, envelope.Cancellation);
        } catch (Exception e) when (IsJsFailure(e, envelope.Cancellation)) {
            return new Error(FailedCode,
                $"{command.GetType().Name} failed in the JS function {command.Function}: {e.Message}");
        } catch (InvalidOperationException e) {
            return new Error(NotReadyCode,
                $"{command.GetType().Name} cannot call the JS function {command.Function}, because this scope has "
                + $"no interactive render (prerender, static render or an /api call): {e.Message}");
        }
    }

    static async Task<TResult> InvokeAsync(IJSRuntime js, JsRequest<TResult> command, CancellationToken cancellation) {
        if (typeof(TResult) == typeof(Unit)) {
            await js.InvokeVoidAsync(command.Function, cancellation, command.Arguments);
            return (TResult)(object)Unit.Value;
        }
        return await js.InvokeAsync<TResult>(command.Function, cancellation, command.Arguments);
    }

    static bool IsJsFailure(Exception e, CancellationToken cancellation) =>
        e is JSException or JSDisconnectedException
        || (e is OperationCanceledException && !cancellation.IsCancellationRequested);
}
