namespace Sample;

public sealed record AddNoteCommand(string Text);

public sealed class AddNoteHandler {
    public Note Handle(AddNoteCommand command) => new(command.Text);
}
