namespace UmpireEngine;

using Facts.Infrastructure;

public sealed class DefinitionSource : IFactSource<DefinitionQuery, IDefinitionLoader> {
    public IDefinitionLoader Read(DefinitionQuery query) => new AppLoader(query.Bin, query.References);
}

public class Definition{
    public void DefineRules(RuleSet set){
        set.For<A>();
    }
}


public class RuleSet
{
    private Rule Define()
    {
        return new Rule();
    }

    public Rule For<T>()
    {
        Rule rule = new Define();
        rule.Add(new TypeSelector<T>());
        return rule;
    }
}

public class Selector
{
    public Selector And<T>(){

    }
}

public class A
{

}

public class B
{

}

public class A2: A
{

}

public class Rule
{
    
}

public interface IRule
{
    
}

public interface IRuleWithTarget
{
    
}