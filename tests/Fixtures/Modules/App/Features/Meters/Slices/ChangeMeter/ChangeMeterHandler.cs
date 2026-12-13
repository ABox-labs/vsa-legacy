namespace Meters.Slices.ChangeMeter;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Requests;

sealed class ChangeMeterHandler<T> : RequestHandler<ChangeMeterRequest<T>, string> where T : struct {
    public override Task<Result<string>> HandleAsync(IEnvelope<ChangeMeterRequest<T>> envelope) =>
        Task.FromResult<Result<string>>($"{typeof(T).Name} {envelope.Message.Delta}");
}
