namespace VsaApp.Features.Shop.Slices.Refund;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Commands;

sealed class RefundHandler : CommandHandler<RefundCommand, RefundResponse> {
    public override Task<Result<RefundResponse>> HandleAsync(IEnvelope<RefundCommand> envelope) =>
        Task.FromResult<Result<RefundResponse>>(new RefundResponse(1));
}
