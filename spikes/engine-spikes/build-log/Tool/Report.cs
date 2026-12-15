using System;
using System.Collections.Generic;
using System.Linq;
using Umpire.Spike.Checking;
using Umpire.Spike.Definition;

namespace Umpire.Spike.Tool;

public static class Report {
    public static void Print(CheckResult result, IReadOnlyList<Element> concepts) {
        Console.WriteLine("\nConcepts of each type:");
        foreach (var type in result.Bindings.Types)
            Console.WriteLine($"  {type.Name,-12} {type.Path,-24} {string.Join(", ", result.Bindings.ConceptsOf(type, concepts))}");

        Console.WriteLine("\nTypes of each concept:");
        foreach (var concept in concepts)
            Console.WriteLine($"  {concept,-12} {string.Join(", ", result.Bindings.TypesOf(concept).Select(t => t.Name))}");

        Console.WriteLine($"\n{result.Rules.Count} rules, {result.Findings.Count} findings:");
        foreach (var finding in result.Findings) Console.WriteLine($"  {finding}");
    }
}
