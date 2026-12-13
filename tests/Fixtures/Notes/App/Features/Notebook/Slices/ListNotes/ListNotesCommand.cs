namespace Notes.Features.Notebook.Slices.ListNotes;

using Umpire.Messages.Contracts;

public sealed record ListNotesCommand : ICommand<ListNotesResponse> {
    public static Effect Effect => Effect.Read;
}
