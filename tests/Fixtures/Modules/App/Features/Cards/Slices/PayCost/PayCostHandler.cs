namespace Cards.Slices.PayCost;

using Resources.Domain.Shared;
using Resources.Slices.ChangeResource;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Requests;

sealed class PayCostHandler(IBus bus)
    : RequestHandler<PayCostRequest, PayCostResult> {
    public override async Task<Result<PayCostResult>> HandleAsync(IEnvelope<PayCostRequest> envelope) {
        var cost = envelope.Message.Cost;
        var changed = await bus.Publish(new ChangeResourceRequest(new ResourceKey(cost.Resource), -cost.Amount), envelope.Cancellation);
        if (!changed.IsSuccess) {
            return changed.Error!;
        }
        if (changed.Value.Changed) {
            await bus.Publish(new CostPaid(cost), envelope.Cancellation);
        }
        return new PayCostResult(changed.Value.Changed, changed.Value.Value);
    }
}
