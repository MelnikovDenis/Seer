using CommandLine;
using Seer.App.Models;
using Seer.App.Services.Options;
using Seer.Console;
using Seer.Console.Utils;

Parser.Default.ParseArguments<ConsoleInput>(args)
    .WithParsed((input) => {
    try
    {
        var templateArray = StringUtils.ParseTwoDimensionalIntArray(input.Template, 3, 3);

        var seer = new Seer.App.Services.Seer(new Random(), new SeerOptions());
        seer.CollectStatistic(new CactpotTemplate(templateArray));

        Console.WriteLine(StringUtils.GetBestChoiceToCactpotFromStatisticObject(seer.Statistic));
    }
    catch(Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }            
    }).WithNotParsed(errs => {
        foreach(var err in errs)
        {
            Console.WriteLine(err.ToString());
        } 
    });