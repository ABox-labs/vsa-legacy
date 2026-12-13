namespace VsaApp.Features.Shop.Slices.Sell;

using Umpire.Messages.Contracts;

public sealed class SellCommand : ICommand<SellResponse> {
    public static Effect Effect => Effect.Read;
}
