namespace Unbound.Slices.Mark;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Requests;

sealed class MarkHandler<T, TLabel> : RequestHandler<MarkRequest<T>, int> {
    public override Task<Result<int>> HandleAsync(IEnvelope<MarkRequest<T>> envelope) =>
        Task.FromResult<Result<int>>(1);
}
