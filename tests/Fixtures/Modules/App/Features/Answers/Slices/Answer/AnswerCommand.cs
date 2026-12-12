namespace Answers.Slices.Answer;

using Umpire.Messages.Contracts;

public sealed record AnswerCommand(string? ErrorCode) : ICommand<AnswerResponse>;
