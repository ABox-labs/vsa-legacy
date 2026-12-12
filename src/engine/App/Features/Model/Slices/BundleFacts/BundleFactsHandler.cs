namespace Model.Slices.BundleFacts;

using Umpire.CheckModel.Export;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Requests;

sealed class BundleFactsHandler : RequestHandler<BundleFactsRequest, BundleFactsResult> {
    public override Task<Result<BundleFactsResult>> HandleAsync(IEnvelope<BundleFactsRequest> envelope) {
        var command = envelope.Message;
        var files = BundleFactsFiles.Write(command.Sources, command.Output);
        return Task.FromResult<Result<BundleFactsResult>>(new BundleFactsResult(files));
    }
}
