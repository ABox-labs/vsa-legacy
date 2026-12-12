namespace Jobs.Slices.CheckJob;

using Operations.Commands;
using Operations.Domain.Shared;

public sealed record CheckJobReport(ReportMode Mode, IReadOnlyList<Finding> Findings) : JobReport(Mode, Findings);
