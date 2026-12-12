namespace Jobs.Slices.BundleJob;

using Operations.Commands;

public sealed record BundleJobCommand(string Bin = "", string Sources = "") : JobCommand<BundleJobReport>("", Bin) {
    public static string Name => "bundle";
}
