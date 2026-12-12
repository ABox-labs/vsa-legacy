namespace VsaApp.Features.Notebook.Slices.Count;

using Umpire.Messages.Contracts;

public sealed record CountCommand : ICommand<CountResponse> {
    public static Effect Effect => Effect.Read;
}
