using System.Collections.Generic;

namespace Umpire.Spike.Definition;

public abstract class Architecture {
    public IReadOnlyList<Rule> Build() {
        var rules = new RuleBook();
        DefineRules(rules);
        return rules.Rules;
    }

    protected abstract void DefineRules(RuleBook rules);
}
