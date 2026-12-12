namespace Umpire.Cli.Features.Versions.Slices.Doctor;

using Umpire.Cli.Plugins.Commands.Commands;
using Umpire.Cli.Plugins.Commands.Domain.Shared;

sealed record DoctorCommand : IToolCommand<DoctorCommand, DoctorResponse> {
    public static CommandForm Form { get; } = new(
        ["doctor"],
        "Makes sure that the tool and the Umpire packages of the app have one version.",
        10);
}
