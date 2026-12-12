namespace Versions.Slices.CheckVersions;

using Versions.Domain.Shared;
using Umpire.Engine.Versions;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Requests;

sealed class CheckVersionsHandler : RequestHandler<CheckVersionsRequest, CheckVersionsResult> {
    public override Task<Result<CheckVersionsResult>> HandleAsync(IEnvelope<CheckVersionsRequest> envelope) =>
        Task.FromResult(Check(envelope.Message));

    static Result<CheckVersionsResult> Check(CheckVersionsRequest command) {
        var expected = PackageVersion.Of(typeof(CheckVersionsHandler).Assembly);
        var slots = VersionSlots.InApp(Path.GetFullPath(command.BlockFolder)).SelectMany(file => file.Slots)
            .Concat(VersionSlots.InBin(Path.GetFullPath(command.Bin)));
        var mismatches = VersionCheck.Mismatches(slots, expected);
        return mismatches is { Count: 0 }
            ? new CheckVersionsResult([])
            : new Error(VersionCheck.Code, VersionCheck.Message(mismatches, expected));
    }
}
