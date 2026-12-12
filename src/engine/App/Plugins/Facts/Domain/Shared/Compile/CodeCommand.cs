namespace Facts.Domain.Shared.Compile;

public sealed record CodeCommand(bool HasConcreteBase, CodeResponse? Response);
