namespace Jobs.Slices.BuildJob;

using Blocks.Domain.Shared;
using Blocks.Slices.FindBlocks;
using Jobs.Infrastructure;
using LoadApp.Domain.Shared;
using LoadApp.Slices.LoadApp;
using Model.Slices.CheckBlock;
using Model.Slices.ExportModel;
using Operations.Domain.Shared;
using Operations.Infrastructure;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Commands;
using Versions.Slices.CheckVersions;

sealed class BuildJobHandler(IBus bus, OperationLog log, RunOptions options)
    : CommandHandler<BuildJobCommand, BuildJobReport> {
    public override async Task<Result<BuildJobReport>> HandleAsync(IEnvelope<BuildJobCommand> envelope) {
        var given = envelope.Message;
        BuildJobCommand job;
        CheckSettings settings;
        try {
            job = given with { Mode = ReportModes.Of(given.Mode, given.Folder) };
            settings = CheckSettings.Of(
                job.Folder, job.References, job.IgnoredFolders, job.ProjectChecks, job.Definitions);
        } catch (Exception e) when (RunCodes.IsConfigError(e) && !given.FailFast) {
            return new BuildJobReport(ReportMode.Error, [RunCodes.ConfigError(e)]);
        }
        options.FailFast = job.FailFast;
        options.Use(settings, job.State);
        var findingsFile = JobFindingsFile.Of(job.Findings, job.Bin, job.Folder);
        await Check(job, envelope.Cancellation);
        log.Add(WarnModeNote(job.Mode!.Value));
        return findingsFile.Save(new BuildJobReport(job.Mode!.Value, [.. log.Findings]));
    }

    static IReadOnlyList<Finding> WarnModeNote(ReportMode mode) => mode == ReportMode.Warn
        ? [new Finding(RunCodes.WarnMode, FindingSeverity.Info,
            "The mode is Warn, so each finding of this run is a warning. Set umpire.check.mode = \"Error\".")]
        : [];

    async Task Check(BuildJobCommand job, CancellationToken ct) {
        var project = job.Project.Length > 0 ? job.Project : job.Folder;
        var used = await Block(job, new FindBlocksRequest(project, job.Bin, job.Block, LibraryRoot: job.LibraryRoot), ct);
        foreach (var folder in used) {
            await Block(job, new FindBlocksRequest(folder, job.Bin, "", IsUsed: true), ct);
        }
    }

    async Task<IReadOnlyList<string>> Block(BuildJobCommand job, FindBlocksRequest find, CancellationToken ct) {
        var blocks = await bus.Publish(find, ct);
        if (!blocks.IsSuccess) {
            return [];
        }
        var tree = blocks.Value.Blocks;
        var before = log.Findings.Count;
        await Check(job, find, blocks.Value, ct);
        log.SetBlockSince(before, tree.Current.Folder);
        return tree.Used;
    }

    async Task Check(BuildJobCommand job, FindBlocksRequest find, FindBlocksResult found, CancellationToken ct) {
        var tree = found.Blocks;
        var versions = await bus.Publish(new CheckVersionsRequest(tree.Current.Folder, job.Bin), ct);
        var app = versions.IsSuccess
            ? await bus.Publish(new LoadAppRequest(tree, found.Bin, job.Skip, find.IsUsed), ct)
            : log.Skip<LoadAppRequest, AppInput>();
        var state = options.StateOf(tree.Current.Folder);
        var export = app.IsSuccess
            ? await bus.Publish(new ExportModelRequest(app.Value, state, job.Mode!.Value), ct)
            : log.Skip<ExportModelRequest, ExportModelResult>();
        if (export.IsSuccess) {
            var projects = found.ProjectsToCheck(find.IsUsed, app.Value.Projects);
            await bus.Publish(new CheckBlockRequest(
                tree.Current.Folder, export.Value.State, job.Mode, projects, tree.InnerFolders, export.Value.Definition,
                Bin: job.Bin), ct);
        } else {
            log.Skip<CheckBlockRequest, CheckBlockResult>();
        }
    }
}
