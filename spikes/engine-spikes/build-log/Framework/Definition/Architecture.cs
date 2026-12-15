using System.Collections.Generic;

namespace Umpire.Spike.Definition;

public abstract class Architecture {
    public IReadOnlyList<IRule> Build() {
        var book = new RuleBook();
        Rules(book);
        return book.Rules;
    }

    protected abstract void Rules(RuleBook rules);
}
