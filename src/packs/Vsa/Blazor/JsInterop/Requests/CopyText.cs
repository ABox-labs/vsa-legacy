namespace Umpire.Vsa.Plugins.JsInterop.Requests;

using Umpire.Messages.Contracts;

public sealed record CopyText(string Text) : JsRequest<Unit> {
    public override string Function => "navigator.clipboard.writeText";

    public override object?[] Arguments => [Text];
}
