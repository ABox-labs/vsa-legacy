namespace Umpire.Hosts.Console;

using Microsoft.Extensions.DependencyInjection;
using System.Runtime.InteropServices;
using Umpire.Kernels;
using Umpire.Messages.Contracts;
using Umpire.Messages.Handlers;

public class ConsoleHost : AppHost {
    readonly CancellationTokenSource stopping = new();
    readonly CancellationTokenSource signalled = new();
    Result<object>? request;
    AppSignals? signals;
    PosixSignalRegistration? terminate;
    Task? work;

    public ConsoleHost() {
    }

    public ConsoleHost(string[] args) : base(args) {
    }

    public override void Dispose() {
        signals?.Dispose();
        signals = null;
        terminate?.Dispose();
        terminate = null;
        stopping.Cancel();
        try {
            work?.GetAwaiter().GetResult();
        } catch (OperationCanceledException) {
        }
        stopping.Dispose();
        signalled.Dispose();
        base.Dispose();
    }

    protected override IServiceProvider BuildProvider(IServiceCollection services) {
        var provider = base.BuildProvider(services);
        if (RequestCatalogServiceCollectionExtensions.NoCatalogWarning(provider) is { } warning) {
            System.Console.Error.WriteLine($"warning: {warning}");
        }
        request = RequestOf(provider.GetService<RequestCatalog>(), Args, provider.GetRequiredService<HostArguments>());
        return provider;
    }

    protected override void Start(IServiceProvider services, AppStop stop) {
        var selected = request!.Value;
        Action onSignal = selected.Error is null && CancelsOnSignal(selected.Value!) ? CancelOperation : () => stop.Request();
        signals = AppSignals.Listen(onSignal);
        terminate = PosixSignalRegistration.Create(PosixSignal.SIGTERM, context => {
            context.Cancel = true;
            onSignal();
        });
        work = HostWork.Run(() => Run(services, selected, stop));
    }

    protected virtual Result<object> RequestOf(RequestCatalog? catalog, string[] args, HostArguments arguments) =>
        CommandLine.RequestOf(catalog, args, arguments);

    protected virtual bool CancelsOnSignal(object request) => false;

    protected virtual int ExitCodeOf(IMessageResult result) =>
        result.Error is not null ? 1 : result.Value is IExitCode code ? code.ExitCode : 0;

    protected override HostArguments Arguments(string[] args) =>
        base.Arguments(CommandLine.Options(args));

    void CancelOperation() {
        try {
            signalled.Cancel();
        } catch (ObjectDisposedException) {
        }
    }

    async Task Run(IServiceProvider services, Result<object> selected, AppStop stop) {
        using var cancel = CancellationTokenSource.CreateLinkedTokenSource(stopping.Token, signalled.Token);
        try {
            using var scope = services.CreateScope();
            var result = selected.Error is { } bindError ? (Result<Unit>)bindError
                : await scope.ServiceProvider.GetRequiredService<Bus>().PublishObject(selected.Value!, cancel.Token).ConfigureAwait(false);
            if (result.Error is { } error) {
                await System.Console.Error.WriteLineAsync($"{error.Code}: {error.Message}").ConfigureAwait(false);
            }
            stop.Request(ExitCodeOf(result));
        } catch (OperationCanceledException) when (signalled.IsCancellationRequested && !stopping.IsCancellationRequested) {
            stop.Request();
        } catch (Exception e) when (e is not OperationCanceledException || !cancel.IsCancellationRequested) {
            await System.Console.Error.WriteLineAsync($"{selected.Value?.GetType().Name} failed: {e.Message}").ConfigureAwait(false);
            stop.Request(1);
        }
    }
}
