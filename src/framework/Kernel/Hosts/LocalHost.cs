namespace Umpire.Kernels;

using Microsoft.Extensions.DependencyInjection;
using Umpire.Messages.Contracts;
using Umpire.Messages.Handlers;

public class LocalHost : AppHost {
    readonly object gate = new();
    readonly ManualResetEventSlim noSends = new(initialState: true);
    IServiceScope? scope;
    int sends;

    // The provider of the one app scope: the scope that SendAsync and the events use. Null before Start and after
    // Dispose. Only a host subclass sees it, for example to resolve a binder of the app scope.
    protected IServiceProvider? AppScope {
        get {
            lock (gate) {
                return scope?.ServiceProvider;
            }
        }
    }

    public override void Dispose() {
        IServiceScope? ended;
        lock (gate) {
            ended = scope;
            scope = null;
        }
        ended?.ServiceProvider.GetService<Bus>()?.CancelPosts();
        if (!HostWork.IsCurrent) {
            noSends.Wait();
        }
        ended?.Dispose();
        base.Dispose();
    }

    internal async Task<IMessageResult> SendMessageAsync(object message, CancellationToken ct) {
        if (message is null) {
            throw new ArgumentNullException(nameof(message));
        }
        var provider = Begin(message.GetType());
        try {
            HostWork.MarkCurrentFlow();
            return await provider.GetRequiredService<Bus>().PublishObject(message, ct).ConfigureAwait(false);
        } finally {
            End();
        }
    }

    internal async Task<IMessageResult> SendOperationAsync(Operation operation, CancellationToken ct) {
        var provider = Begin(null);
        try {
            HostWork.MarkCurrentFlow();
            return await provider.SendAsync(operation, ct).ConfigureAwait(false);
        } finally {
            End();
        }
    }

    protected override void Start(IServiceProvider services, AppStop stop) {
        var started = services.CreateScope();
        if (started.ServiceProvider.GetService<ScopeContext>() is { } scopeContext) {
            scopeContext.Context = SynchronizationContext.Current;
        }
        started.ServiceProvider.JoinRouter();
        lock (gate) {
            scope = started;
        }
    }

    IServiceProvider Begin(Type? message) {
        lock (gate) {
            var provider = scope?.ServiceProvider ?? throw LocalHostApps.NotRunning(GetType().Name);
            if (message is not null && !IsRequest(message)) {
                throw new InvalidOperationException(
                    $"{GetType().Name} does not expose {message.FullName}. A host exposes only requests: "
                    + "send a message that implements IRequest<TResponse>.");
            }
            sends++;
            noSends.Reset();
            return provider;
        }
    }

    static bool IsRequest(Type message) =>
        message.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequest<>));

    void End() {
        lock (gate) {
            sends--;
            if (sends == 0) {
                noSends.Set();
            }
        }
    }
}
