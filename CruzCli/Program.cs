using CruzCli.Commands;

class Program
{
    static async Task Main(string[] args)
    {
        if (args.Length < 1)
        {
            Console.WriteLine("Usage: cruz <command> [options]");
            return;
        }

        string command = args[0].ToLower();

        switch (command)
        {
            case "plugin":
                PluginCommand pluginCmd = new();
                await pluginCmd.ExecuteAsync(args.Skip(1).ToArray());
                break;
            default:
                Console.WriteLine($"Unknown command: {command}");
                break;
        }
    }
}
