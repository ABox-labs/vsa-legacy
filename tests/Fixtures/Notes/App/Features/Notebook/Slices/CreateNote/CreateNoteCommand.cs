namespace Notes.Features.Notebook.Slices.CreateNote;

using Umpire.Messages.Contracts;

public sealed record CreateNoteCommand(Guid AuthorId, string Title) : ICommand<CreateNoteResponse>;
