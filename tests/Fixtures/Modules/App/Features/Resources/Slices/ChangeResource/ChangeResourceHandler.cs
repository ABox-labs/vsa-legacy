namespace Resources.Slices.ChangeResource;

using Resources.Domain;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Requests;

sealed class ChangeResourceHandler(Wallet wallet) : RequestHandler<ChangeResourceRequest, ChangeResourceResult> {
    public override Task<Result<ChangeResourceResult>> HandleAsync(IEnvelope<ChangeResourceRequest> envelope) {
        var changed = wallet.TryChange(envelope.Message.Resource, envelope.Message.Delta, out var value);
        return Task.FromResult<Result<ChangeResourceResult>>(new ChangeResourceResult(changed, value));
    }
}
