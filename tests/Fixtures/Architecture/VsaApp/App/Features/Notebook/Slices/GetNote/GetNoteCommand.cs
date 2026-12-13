namespace VsaApp.Features.Notebook.Slices.GetNote;

using Umpire.Messages.Contracts;

public sealed record GetNoteCommand(string Title) : ICommand<GetNoteResponse> {
    public static Effect Effect => Effect.Read;
}
