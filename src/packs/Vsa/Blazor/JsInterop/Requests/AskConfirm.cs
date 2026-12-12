namespace Umpire.Vsa.Plugins.JsInterop.Requests;

public sealed record AskConfirm(string Text) : JsRequest<bool> {
    public override string Function => "confirm";

    public override object?[] Arguments => [Text];
}
