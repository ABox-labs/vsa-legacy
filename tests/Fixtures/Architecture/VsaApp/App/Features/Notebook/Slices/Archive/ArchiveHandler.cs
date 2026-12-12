namespace VsaApp.Features.Notebook.Slices.Archive;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Requests;

sealed class ArchiveHandler : RequestHandler<ArchiveRequest, ArchiveResult> {
    public override Task<Result<ArchiveResult>> HandleAsync(IEnvelope<ArchiveRequest> envelope) =>
        Task.FromResult<Result<ArchiveResult>>(new ArchiveResult(true));
}
