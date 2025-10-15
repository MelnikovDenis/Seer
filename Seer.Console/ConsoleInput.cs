using CommandLine;

namespace Seer.Console;

public class ConsoleInput
{
    [Option('t', "template", Required = true, HelpText = "Cactpot template. Example: \"1 0 5 4 0 0 0 3 0\"")]
    public string Template { get; set; } = string.Empty;
}
