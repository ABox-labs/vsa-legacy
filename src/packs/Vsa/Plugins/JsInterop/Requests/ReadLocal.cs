namespace Umpire.Vsa.Plugins.JsInterop.Requests;

public sealed record ReadLocal(string Key) : JsRequest<string?> {
    public override string Function => "localStorage.getItem";

    public override object?[] Arguments => [Key];
}
