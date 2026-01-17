using System;
using System.Linq;
using System.Threading.Tasks;
using PluginSdk.Tooling;

namespace CruzCli.Commands;

class PluginCommand : ICommand
{
    public async Task ExecuteAsync(string[] args)
    {
        if (args.Length < 1)
        {
            Console.WriteLine("Usage: cruz plugin <subcommand> [options]");
            return;
        }

        string subcommand = args[0].ToLower();

        switch (subcommand)
        {
            case "create":
                await ExecuteCreateAsync(args.Skip(1).ToArray());
                break;
            default:
                Console.WriteLine($"Unknown plugin subcommand: {subcommand}");
                break;
        }
    }

    private static async Task ExecuteCreateAsync(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Usage: cruz plugin create <PluginName> <OutputDir>");
            return;
        }

        string pluginName = args[0];
        string outputDir = args[1];

        try
        {
            await PluginGenerator.GeneratePluginAsync(pluginName, outputDir);
            Console.WriteLine($"Plugin {pluginName} generated successfully in {outputDir}");
        }
        catch (PluginSdkCorruptionException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex}");
        }
    }
}
