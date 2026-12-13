namespace SampleApp.Features.SampleModule.Slices.GetStatus;

using Umpire.Messages.Contracts;

public sealed record GetStatusCommand : ICommand<GetStatusResponse> {
    public static Effect Effect => Effect.Read;
}
