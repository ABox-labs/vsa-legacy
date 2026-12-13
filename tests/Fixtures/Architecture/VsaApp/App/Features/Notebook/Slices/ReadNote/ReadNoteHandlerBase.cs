namespace VsaApp.Features.Notebook.Slices.ReadNote;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Commands;

abstract class ReadNoteHandlerBase : CommandHandler<ReadNoteCommand, ReadNoteResponse> {
    public override Task<Result<ReadNoteResponse>> HandleAsync(IEnvelope<ReadNoteCommand> envelope) =>
        Task.FromResult<Result<ReadNoteResponse>>(new ReadNoteResponse());
}
