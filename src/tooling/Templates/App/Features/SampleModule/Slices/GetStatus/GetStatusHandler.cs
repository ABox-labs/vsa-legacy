namespace SampleApp.Features.SampleModule.Slices.GetStatus;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Commands;

sealed class GetStatusHandler : CommandHandler<GetStatusCommand, GetStatusResponse> {
    public override Task<Result<GetStatusResponse>> HandleAsync(IEnvelope<GetStatusCommand> envelope) =>
        Task.FromResult<Result<GetStatusResponse>>(new GetStatusResponse("SampleModule", "Ready"));
}
