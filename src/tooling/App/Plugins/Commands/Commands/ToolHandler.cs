namespace Umpire.Cli.Plugins.Commands.Commands;

using Umpire.Cli.Plugins.Commands.Commands;
using Umpire.Cli.Plugins.Commands.Domain.Shared;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Commands;

public abstract class ToolHandler<TCommand, TResponse> : CommandHandler<TCommand, TResponse>
    where TCommand : class, ICommand<TResponse>
    where TResponse : ToolResponse {
    public sealed override async Task<Result<TResponse>> HandleAsync(IEnvelope<TCommand> envelope) {
        try {
            return await Run(envelope.Message, envelope.Cancellation).ConfigureAwait(false);
        } catch (UmpireException e) {
            return new Error(UmpireException.Code, e.Message);
        } catch (Exception e) when (e is not OperationCanceledException) {
            return new Error(UmpireException.Code, e.ToString());
        }
    }

    protected abstract Task<TResponse> Run(TCommand request, CancellationToken ct);
}
