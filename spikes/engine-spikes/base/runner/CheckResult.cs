using System.Collections.Generic;
using Umpire.Spike.Binding;
using Umpire.Spike.Checking;
using Umpire.Spike.Definition;

namespace Umpire.Spike.Runner;

public sealed record CheckResult(Bindings Bindings, IReadOnlyList<IRule> Rules, IReadOnlyList<Finding> Findings);
