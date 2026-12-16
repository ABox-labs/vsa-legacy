using System.IO;
using Umpire.Spike.MsbuildArgs;
using Umpire.Spike.Runner;

return args switch {
    ["check"] => ConfigCheck.Run(Directory.GetCurrentDirectory()),
    ["check", var folder] when Directory.Exists(folder) => ConfigCheck.Run(folder),
    _ => CheckCommand.Run(args, new MsbuildArgsFacts()),
};
