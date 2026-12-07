namespace Composition.Tests.Operations.Shop;

using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Umpire.Kernels;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Contracts.Commands;
using Umpire.Vsa.Contracts.Requests;
using Umpire.Vsa.Handlers.Requests;

public sealed class RequestConverterTests {
    static readonly RequestCatalog Catalog = RequestCatalog.Of(new AppTypes(new FixedModules(new ShopModule())));

    [Test]
    public void The_full_name_binds_each_text_value_to_the_request() {
        var item = Guid.NewGuid();

        var result = Bind("shop/buy", ("item", item.ToString()), ("count", "3"), ("colors", "red, blue"), ("size", "Large"));

        Assert.That(result.Value, Is.EqualTo(new BuyRequest(item, 3, Colors.Red | Colors.Blue, Size.Large)));
    }

    [Test]
    public void A_unique_short_name_and_a_default_value_work() {
        var item = Guid.NewGuid();

        var result = Bind("buy", ("Item", item.ToString()), ("colors", "red"));

        Assert.That(result.Value, Is.EqualTo(new BuyRequest(item, 1, Colors.Red, null)));
    }

    [Test]
    public void A_null_value_gives_null() {
        var result = Bind("shop/buy", ("item", Guid.Empty.ToString()), ("colors", "red"), ("size", null));

        Assert.That(((BuyRequest)result.Value).Size, Is.Null);
    }

    [Test]
    public void A_missing_value_with_no_default_is_not_valid() {
        var result = Bind("shop/buy", ("colors", "red"));

        Assert.That(result.Error?.Code, Is.EqualTo("request.not_valid"));
        Assert.That(result.Error?.Message, Is.EqualTo("BuyRequest needs the value 'Item'."));
    }

    [TestCase("count", "many")]
    [TestCase("colors", "green")]
    [TestCase("item", "not-a-guid")]
    public void A_value_that_does_not_convert_is_not_valid(string key, string text) {
        var values = new JsonObject { ["item"] = Guid.Empty.ToString(), ["colors"] = "red", [key] = text };

        var result = Catalog.Bind("shop/buy", values);

        Assert.That(result.Error?.Code, Is.EqualTo("request.not_valid"));
        Assert.That(result.Error?.Message, Does.Contain($"$.{key}").IgnoreCase);
    }

    [Test]
    public void A_null_for_a_value_type_is_not_valid() {
        var result = Bind("shop/buy", ("item", null), ("colors", "red"));

        Assert.That(result.Error?.Code, Is.EqualTo("request.not_valid"));
        Assert.That(result.Error?.Message, Does.Contain("$.item"));
    }

    // The console host gives each option as a string node.
    [Test]
    public void Console_text_values_bind_to_a_number_a_string_a_bool_an_enum_and_a_nullable() {
        var result = Bind("shop/task", ("title", "123"), ("priority", "2"), ("done", "true"), ("size", "small"), ("due", "2026-12-07"));

        Assert.That(result.Value, Is.EqualTo(new TaskRequest("123", 2, true, Size.Small, new DateTime(2026, 12, 7))));
    }

    [Test]
    public void Console_text_values_keep_the_defaults_of_missing_values() {
        var result = Bind("shop/task", ("title", "Write"));

        Assert.That(result.Value, Is.EqualTo(new TaskRequest("Write")));
    }

    [Test]
    public void A_missing_required_console_value_is_not_valid() {
        var result = Bind("shop/task", ("priority", "2"));

        Assert.That(result.Error?.Message, Is.EqualTo("TaskRequest needs the value 'Title'."));
    }

    // This is why the console host does not parse a JSON literal first: "123" would become a number, and a number is not a string.
    [Test]
    public void A_number_node_for_a_string_value_is_not_valid() {
        var result = Catalog.Bind("shop/task", new JsonObject { ["title"] = 123 });

        Assert.That(result.Error?.Code, Is.EqualTo("request.not_valid"));
    }

    [Test]
    public void A_web_body_binds_json_values_a_list_and_a_nested_object() {
        var body = JsonNode.Parse("""
            { "title": "Ship", "done": true, "priority": 3,
              "address": { "city": "Lisbon", "zip": 1000 }, "tags": ["a", "b"] }
            """)!.AsObject();

        var result = Catalog.Bind("shop/order", body);

        var order = (OrderRequest)result.Value;
        Assert.That(order.Address, Is.EqualTo(new Address("Lisbon", 1000)));
        Assert.That(order.Tags, Is.EqualTo(new[] { "a", "b" }));
        Assert.That(order.Title, Is.EqualTo("Ship"));
        Assert.That(order.Done, Is.True);
        Assert.That(order.Priority, Is.EqualTo(3));
    }

    [Test]
    public void A_list_as_text_is_not_valid() {
        var result = Bind("shop/tag", ("tags", "[\"a\",\"b\"]"));

        Assert.That(result.Error?.Code, Is.EqualTo("request.not_valid"));
        Assert.That(result.Error?.Message, Does.Contain("$.tags"));
    }

    [Test]
    public void Two_requests_with_one_name_fail_only_when_a_caller_uses_that_name() {
        var result = Bind("shop/twin");

        Assert.That(result.Error?.Code, Is.EqualTo(RequestCatalog.AmbiguousCode));
        Assert.That(Bind("shop/buy", ("item", Guid.Empty.ToString())).IsSuccess, Is.True);
    }

    [Test]
    public void A_handler_of_an_abstract_request_accepts_each_derived_request() {
        Assert.That(Catalog.Has(typeof(ShapeRequest)), Is.True);
        Assert.That(Catalog.Has(typeof(CircleRequest)), Is.True);
        Assert.That(Catalog.Names, Does.Not.Contain("shop/shape"));
    }

    [Test]
    public void An_unknown_name_is_not_found_and_lists_the_names() {
        var result = Bind("shop/steal");

        Assert.That(result.Error?.Code, Is.EqualTo("request.not_found"));
        Assert.That(result.Error?.Message, Does.Contain("shop/buy"));
    }

    [Test]
    public void The_converter_accepts_only_requests() {
        Assert.That(Catalog.Has(typeof(BuyRequest)), Is.True);
        Assert.That(Catalog.Has(typeof(RestockCommand)), Is.False);
        Assert.That(Catalog.Names, Does.Contain("shop/buy"));
    }

    [Test]
    public async Task An_operation_with_no_converter_gives_an_error() {
        using var services = new ServiceCollection().BuildServiceProvider();

        var result = await services.SendAsync("shop/buy", []);

        Assert.That(result.Error?.Code, Is.EqualTo(RequestCatalogServiceCollectionExtensions.NoCatalogCode));
    }

    static Result<object> Bind(string name, params (string Key, string? Value)[] values) {
        var json = new JsonObject();
        foreach (var value in values) {
            json[value.Key] = value.Value is null ? null : JsonValue.Create(value.Value);
        }
        return Catalog.Bind(name, json);
    }

    public sealed class ShopModule : Module;

    [Flags]
    public enum Colors {
        None = 0,
        Red = 1,
        Blue = 2,
    }

    public enum Size {
        Small,
        Large,
    }

    public sealed record BuyRequest(Guid Item, int Count = 1, Colors Colors = Colors.None, Size? Size = null) : IRequest<BuyResponse> {
        public static string Group => "shop";
    }

    public sealed record BuyResponse(bool Done) : IResponse;

    public sealed record TaskRequest(string Title, int Priority = 1, bool Done = false, Size? Size = null, DateTime? Due = null)
        : IRequest<BuyResponse> {
        public static string Group => "shop";
    }

    public sealed class TaskHandler : RequestHandler<TaskRequest, BuyResponse> {
        public override Task<Result<BuyResponse>> HandleAsync(IEnvelope<TaskRequest> envelope) =>
            Task.FromResult<Result<BuyResponse>>(new BuyResponse(true));
    }

    public sealed record Address(string City, int Zip);

    public sealed record OrderRequest(string Title, bool Done, int Priority, Address Address, IReadOnlyList<string> Tags) : IRequest<BuyResponse> {
        public static string Group => "shop";
    }

    public sealed class OrderHandler : RequestHandler<OrderRequest, BuyResponse> {
        public override Task<Result<BuyResponse>> HandleAsync(IEnvelope<OrderRequest> envelope) =>
            Task.FromResult<Result<BuyResponse>>(new BuyResponse(true));
    }

    public sealed record TagRequest(IReadOnlyList<string> Tags) : IRequest<BuyResponse>;

    public sealed class TagHandler : RequestHandler<TagRequest, BuyResponse> {
        public override Task<Result<BuyResponse>> HandleAsync(IEnvelope<TagRequest> envelope) =>
            Task.FromResult<Result<BuyResponse>>(new BuyResponse(true));
    }

    public sealed record FirstTwinRequest : IRequest<BuyResponse> {
        public static string Name => "twin";
    }

    public sealed record SecondTwinRequest : IRequest<BuyResponse> {
        public static string Name => "twin";
    }

    public sealed class FirstTwinHandler : RequestHandler<FirstTwinRequest, BuyResponse> {
        public override Task<Result<BuyResponse>> HandleAsync(IEnvelope<FirstTwinRequest> envelope) =>
            Task.FromResult<Result<BuyResponse>>(new BuyResponse(true));
    }

    public sealed class SecondTwinHandler : RequestHandler<SecondTwinRequest, BuyResponse> {
        public override Task<Result<BuyResponse>> HandleAsync(IEnvelope<SecondTwinRequest> envelope) =>
            Task.FromResult<Result<BuyResponse>>(new BuyResponse(true));
    }

    public abstract record ShapeRequest : IRequest<BuyResponse>;

    public sealed record CircleRequest(int Radius) : ShapeRequest;

    public sealed class ShapeHandler : RequestHandler<ShapeRequest, BuyResponse> {
        public override Task<Result<BuyResponse>> HandleAsync(IEnvelope<ShapeRequest> envelope) =>
            Task.FromResult<Result<BuyResponse>>(new BuyResponse(true));
    }

    public sealed record RestockCommand(int Count) : ICommand<int>;

    public sealed class BuyHandler : RequestHandler<BuyRequest, BuyResponse> {
        public override Task<Result<BuyResponse>> HandleAsync(IEnvelope<BuyRequest> envelope) =>
            Task.FromResult<Result<BuyResponse>>(new BuyResponse(true));
    }
}
