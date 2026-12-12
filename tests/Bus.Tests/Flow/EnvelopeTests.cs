namespace Bus.Tests.Flow.Envelopes;

using Umpire.Kernels;
using Umpire.Messages.Contracts;
using Umpire.Messages.Handlers;

public sealed class EnvelopeTests {
    [Test]
    public async Task F3_a_publish_from_an_after_hook_runs_inline_with_depth_1_and_the_outer_envelope_as_parent() {
        await using var bus = TestBus.Start(new EnvelopeModule());

        var result = await bus.Publish(new Strike(3));

        Assert.That(result.Value, Is.EqualTo(6));
        Assert.That(result.Envelope!.Depth, Is.EqualTo(0));
        Assert.That(result.Envelope.Parent, Is.Null);
        Assert.That(bus.Lines, Is.EqualTo(new[] { "strike", "after:start", "echo:1:Strike", "after:done" }));
    }

    [Test]
    public async Task F4_the_envelope_state_is_Accepted_after_a_run_and_Rejected_after_a_validator_reject() {
        await using var bus = TestBus.Start(new EnvelopeModule());

        var accepted = await bus.Publish(new Strike(3));
        var rejected = await bus.Publish(new Strike(-1));

        Assert.That(accepted.Envelope!.State, Is.EqualTo(EnvelopeState.Accepted));
        Assert.That(rejected.Envelope!.State, Is.EqualTo(EnvelopeState.Rejected));
        Assert.That(rejected.Error, Is.EqualTo(new Error("strike.negative", "Strike with zero or more.")));
    }

    [Test]
    public async Task M2_a_command_published_as_a_message_gives_a_result_with_its_envelope() {
        await using var bus = TestBus.Start(new EnvelopeModule(), new PipelineBuilder(typeof(ICommand<>)));

        var result = await bus.Publish((IMessage)new Add(2));

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Envelope!.Message, Is.EqualTo(new Add(2)));
        Assert.That(bus.Lines, Is.EqualTo(new[] { "add:2" }));
    }

    [Test]
    public async Task M2_a_failed_command_published_as_a_message_gives_the_error_with_its_envelope() {
        await using var bus = TestBus.Start(new EnvelopeModule(), new PipelineBuilder(typeof(ICommand<>)));

        var result = await bus.Publish((IMessage)new Add(-2));

        Assert.That(result.Error, Is.EqualTo(new Error("add.negative", "Add zero or more.")));
        Assert.That(result.Envelope!.Message, Is.EqualTo(new Add(-2)));
        Assert.That(bus.Lines, Is.EqualTo(new[] { "add:-2" }));
    }
}

public sealed class EnvelopeModule : Module;

public sealed record Echo : IMessage;

public sealed record Strike(int Damage) : IMessage<int>;

public sealed record Add(int Count) : ICommand<int>;

public sealed class AddResponder(Lines lines) : Responder<Add, int> {
    public override Task<Result<int>> HandleAsync(IEnvelope<Add> envelope) {
        lines.Add($"add:{envelope.Message.Count}");
        Result<int> result = envelope.Message.Count < 0 ? new Error("add.negative", "Add zero or more.") : envelope.Message.Count;
        return Task.FromResult(result);
    }
}

public sealed class StrikeAfter(Lines lines, IBus bus) : AfterHook<Strike> {
    public override async Task AfterAsync(IEnvelope<Strike> envelope, IMessageResult outcome) {
        if (!outcome.IsSuccess) {
            return;
        }
        lines.Add("after:start");
        await bus.Publish(new Echo());
        lines.Add("after:done");
    }
}

public sealed class EchoReaction(Lines lines) : Reaction<Echo> {
    public override Task<Result> HandleAsync(IEnvelope<Echo> envelope) {
        var inner = (Envelope)envelope;
        lines.Add($"echo:{inner.Depth}:{inner.Parent?.Message.GetType().Name}");
        return Task.FromResult(Result.Success);
    }
}

public sealed class StrikeCheck : Validator<Strike> {
    public override Error? Validate(IEnvelope<Strike> envelope) =>
        envelope.Message.Damage < 0 ? new Error("strike.negative", "Strike with zero or more.") : null;
}

public sealed class StrikeResponder(Lines lines) : Responder<Strike, int> {
    public override Task<Result<int>> HandleAsync(IEnvelope<Strike> envelope) {
        lines.Add("strike");
        return Task.FromResult<Result<int>>(envelope.Message.Damage * 2);
    }
}
