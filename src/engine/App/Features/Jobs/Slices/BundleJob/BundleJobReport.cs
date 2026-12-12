namespace Jobs.Slices.BundleJob;

using Operations.Commands;
using Operations.Domain.Shared;

public sealed record BundleJobReport(ReportMode Mode, IReadOnlyList<Finding> Findings) : JobReport(Mode, Findings);
