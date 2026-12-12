namespace SampleApp.Features.SampleModule.Slices.SampleAction;

using Umpire.Messages.Contracts;

public sealed record SampleActionCommand : ICommand<SampleActionResponse>;
