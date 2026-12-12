namespace Till.Slices.Put;

using Till.Domain.Shared;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Requests;

sealed class PutHandler<T> : RequestHandler<PutRequest<T>, int> where T : struct, IAmount {
    public override Task<Result<int>> HandleAsync(IEnvelope<PutRequest<T>> envelope) =>
        Task.FromResult<Result<int>>(envelope.Message.Amount);
}
