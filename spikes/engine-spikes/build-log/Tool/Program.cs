using System.IO;
using Umpire.Spike.Tool;

return args is ["check", var rules] ? CheckCommand.Run(Path.GetFullPath(rules)) : Usage.Print();
