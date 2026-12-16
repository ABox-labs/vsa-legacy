using System.IO;
using Umpire.Spike.Tool;

return args switch {
    ["check"] => Check.Run(Directory.GetCurrentDirectory(), null),
    ["check", var folder] => Check.Run(folder, null),
    ["check", "--architecture", var architecture] => Check.Run(Directory.GetCurrentDirectory(), architecture),
    ["check", var folder, "--architecture", var architecture] => Check.Run(folder, architecture),
    _ => Usage(),
};

static int Usage() {
    System.Console.WriteLine("umpire check [folder] [--architecture \"<type>, <assembly>\"]");
    return 2;
}
