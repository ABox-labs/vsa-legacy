namespace Umpire.Messages.Handlers;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Umpire.Kernels;
using Umpire.Messages.Contracts;

static class StartCheck {
    internal static void Run(Pipelines pipelines, IServiceProvider root, TypesOf types) {
        var checks = root.GetService<MessageChecks>() ?? new MessageChecks();
        var log = root.GetService<ILoggerFactory>()?.CreateLogger("Umpire.Messages");
        ThrowIfAny(UnclosedErrors(types));
        var known = MessageTypes.MessagesIn(types).ToList();
        ThrowIfAny(pipelines.ShapeErrors(types, known));
        var reported = new List<string>();
        ThrowIfAny(pipelines.PlanErrors(known, checks, (level, text) => {
            switch (level) {
                case MessageCheckLevel.Error:
                    reported.Add(text);
                    break;
                case MessageCheckLevel.Warning:
                    log?.LogWarning("{Check}", text);
                    break;
                case MessageCheckLevel.Info:
                    log?.LogInformation("{Check}", text);
                    break;
            }
        }));
        ThrowIfAny(reported);
    }

    static List<string> UnclosedErrors(TypesOf types) {
        List<ServiceImplementation> found = [.. new[] { typeof(IHandler), typeof(Validator<>), typeof(BeforeHook<>), typeof(AfterHook<>) }
            .SelectMany(types.Of)
            .Where(f => f.Service.IsGenericType || MessageTypes.IsHandler(f.Implementation))];
        var closedDefinitions = new HashSet<Type>(found.Select(f => f.Implementation)
            .Where(t => t.IsConstructedGenericType)
            .Select(t => t.GetGenericTypeDefinition()));
        return [.. found
            .Where(f => f.Implementation.IsGenericTypeDefinition && types.Scope.InNamespaces(f.Implementation)
                && !closedDefinitions.Contains(f.Implementation)
                && !MessageTypes.ClosesFromMessage(f.Implementation, PatternsOf(f)))
            .Select(f => f.Implementation)
            .Distinct()
            .Select(UnclosedText)];
    }

    static IEnumerable<Type> PatternsOf(ServiceImplementation found) =>
        found.Service.IsGenericType ? [found.Service.GetGenericArguments()[0]] : MessageTypes.OfHandler(found.Implementation);

    static string UnclosedText(Type open) =>
        $"{OpenGenerics.NameOf(open)} has no type argument. "
        + $"Mark a type that meets the constraints of {string.Join(", ", open.GetGenericArguments().Select(p => p.Name))} "
        + "with [AutoClose], or remove the AddTypesOf call of its base.";

    static void ThrowIfAny(List<string> errors) {
        if (errors.Count > 0) {
            throw new InvalidOperationException(string.Join(Environment.NewLine, errors));
        }
    }
}
