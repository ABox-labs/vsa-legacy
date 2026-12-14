namespace Sample;

public sealed partial class PayHandler {
    // Allowed: the Domain of another feature.
    public Note? LastNote { get; set; }

    // Violation: a slice of another feature, inside a lambda in an async method.
    public async Task<object> Run() {
        await Task.Yield();
        Func<string, object> make = text => new AddNoteCommand(text);
        return make("pay");
    }
}
