namespace VsaApp.Features.Notebook.Slices.Ping;

using Umpire.Messages.Contracts;

public sealed record PingCommand : ICommand<PingResponse> {
    public static Effect Effect => Effect.Read;
}
