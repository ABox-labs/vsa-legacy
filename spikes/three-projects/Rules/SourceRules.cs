using Source;

namespace Rules;

public static class SourceRules {
    public static readonly IReadOnlyList<Denies> All = [Rule.For<Handler>().Denies<Repository>()];
}
