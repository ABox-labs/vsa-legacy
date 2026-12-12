namespace Umpire.Vsa.Plugins.JsInterop.Requests;

using Umpire.Messages.Contracts;

public sealed record WriteLocal(string Key, string Value) : JsRequest<Unit> {
    public override string Function => "localStorage.setItem";

    public override object?[] Arguments => [Key, Value];
}
