namespace Answers.Slices.Answer;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Contracts.Requests;

public sealed record AnswerRequest(string? ErrorCode) : IRequest<AnswerResponse>;
