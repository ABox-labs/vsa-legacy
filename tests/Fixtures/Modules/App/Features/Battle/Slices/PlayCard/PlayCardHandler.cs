namespace Battle.Slices.PlayCard;

using Cards.Domain.Shared;
using Cards.Slices.PayCost;
using Resources.Domain.Shared;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Commands;

sealed class PlayCardHandler(IBus bus) : CommandHandler<PlayCardCommand, PlayCardResponse> {
    public override async Task<Result<PlayCardResponse>> HandleAsync(IEnvelope<PlayCardCommand> envelope) {
        var cost = new Cost(ResourceKeys.Mana.Name, envelope.Message.Mana);
        var paid = await bus.Publish(new PayCostRequest(cost), envelope.Cancellation);
        return paid.IsSuccess ? new PlayCardResponse(paid.Value.Paid, paid.Value.Left) : paid.Error!;
    }
}
