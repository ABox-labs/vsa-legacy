namespace Notes.Features.Notebook.Slices.DeleteNote;

using Umpire.Messages.Contracts;

public sealed record DeleteNoteCommand(Guid Id) : ICommand<DeleteNoteResponse> {
    public static Effect Effect => Effect.Delete;
}
