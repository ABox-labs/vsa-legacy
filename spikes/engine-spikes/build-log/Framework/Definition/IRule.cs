using System.Collections.Generic;
using Umpire.Spike.Binding;
using Umpire.Spike.Checking;

namespace Umpire.Spike.Definition;

public interface IRule {
    IEnumerable<Finding> Check(Bindings bindings);
}
