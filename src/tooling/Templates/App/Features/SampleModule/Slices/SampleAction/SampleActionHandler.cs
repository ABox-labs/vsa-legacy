namespace SampleApp.Features.SampleModule.Slices.SampleAction;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Commands;

sealed class SampleActionHandler : CommandHandler<SampleActionCommand, SampleActionResponse> {
    public override Task<Result<SampleActionResponse>> HandleAsync(IEnvelope<SampleActionCommand> envelope) =>
        Task.FromResult<Result<SampleActionResponse>>(new SampleActionResponse());
}
