namespace SampleApp.Features.SampleModule.Slices.SampleChange;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Requests;

sealed class SampleChangeHandler : RequestHandler<SampleChangeRequest, SampleChangeResult> {
    public override Task<Result<SampleChangeResult>> HandleAsync(IEnvelope<SampleChangeRequest> envelope) =>
        Task.FromResult<Result<SampleChangeResult>>(new SampleChangeResult());
}
