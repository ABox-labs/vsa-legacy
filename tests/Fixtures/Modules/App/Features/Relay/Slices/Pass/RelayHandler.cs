namespace Relay.Slices.Pass;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Requests;

sealed class RelayHandler<T> : RequestHandler<RelayRequest<T>, string> {
    public override Task<Result<string>> HandleAsync(IEnvelope<RelayRequest<T>> envelope) =>
        Task.FromResult<Result<string>>($"{typeof(T).Name} {envelope.Message.Value}");
}
