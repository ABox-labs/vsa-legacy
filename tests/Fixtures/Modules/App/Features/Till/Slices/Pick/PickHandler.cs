namespace Till.Slices.Pick;

using Till.Domain.Shared;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Requests;

sealed class PickHandler<T> : RequestHandler<PickRequest<T>, string> where T : struct, IAmount {
    public override Task<Result<string>> HandleAsync(IEnvelope<PickRequest<T>> envelope) =>
        Task.FromResult<Result<string>>(typeof(T).Name);
}
