namespace Answers.Slices.Answer;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Commands;

sealed class AnswerHandler : CommandHandler<AnswerCommand, AnswerResponse> {
    public override Task<Result<AnswerResponse>> HandleAsync(IEnvelope<AnswerCommand> envelope) =>
        Task.FromResult<Result<AnswerResponse>>(envelope.Message.ErrorCode is { } code
            ? new Error(code, "The test error.")
            : new AnswerResponse("done"));
}
