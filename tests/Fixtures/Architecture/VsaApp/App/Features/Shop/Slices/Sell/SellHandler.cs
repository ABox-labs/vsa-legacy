namespace VsaApp.Features.Shop.Slices.Sell;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Commands;

sealed class SellHandler(IBus bus) : CommandHandler<SellCommand, SellResponse> {
    public override async Task<Result<SellResponse>> HandleAsync(IEnvelope<SellCommand> envelope) {
        await bus.Publish(new Sold(), CancellationToken.None);
        return new SellResponse();
    }
}
