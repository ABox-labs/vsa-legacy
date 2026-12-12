namespace VsaApp.Features.Shop.Slices.Refund;

using Umpire.Messages.Contracts;

public sealed record RefundCommand : ICommand<RefundResponse> {
    public static Effect Effect => Effect.Read;
}
