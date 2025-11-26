using Spectre.Console.Cli;
using CompressMe.CLI.Services;
using Spectre.Console;

namespace CompressMe.CLI;

internal static class Program
{
    public static async Task<int> Main(string[] args)
    {
        SixLabors.ImageSharp.Configuration.Default.PreferContiguousImageBuffers = true;

        var app = new CommandApp();

        // Настраиваем команды
        AppConfigurator.Configure(app);

        try
        {
            return await app.RunAsync(args);
        }
        catch (CommandRuntimeException ex)
        {
            AnsiConsole.MarkupLine($"[red]Error:[/] {ex.Message}");
            return 1;
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[bold red]Unexpected Error:[/] {ex.Message}");
            return 2;
        }
    }
}