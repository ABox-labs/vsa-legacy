using System;
using System.Collections.Generic;
using System.Linq;
using Umpire.Spike.Definition;

namespace Umpire.Spike.Tool;

public static class Report {
    public static void Print(CheckContext context, IReadOnlyList<Rule> rules, IReadOnlyList<Finding> findings, IReadOnlyList<Type> concepts) {
        Console.WriteLine("\nConcepts of each type:");
        foreach (var type in context.Types)
            Console.WriteLine($"  {type.Name,-12} {context.PathOf(type),-24} {string.Join(", ", concepts.Where(concept => new Selection().Add(concept).Matches(type, context)).Select(concept => concept.Name))}");

        Console.WriteLine($"\n{rules.Count} rules, {findings.Count} findings:");
        foreach (var finding in findings) Console.WriteLine($"  {finding}");
    }
}
