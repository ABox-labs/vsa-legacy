namespace VsaApp.Features.Notebook.Slices.ReadNote;

using Umpire.Messages.Contracts;

public sealed record ReadNoteCommand : ICommand<ReadNoteResponse> {
    public static Effect Effect => Effect.Read;
}
