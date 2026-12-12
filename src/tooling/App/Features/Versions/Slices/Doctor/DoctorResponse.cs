namespace Umpire.Cli.Features.Versions.Slices.Doctor;

using Umpire.Cli.Plugins.Commands.Commands;

sealed record DoctorResponse(int ExitCode) : ToolResponse(ExitCode);
