using CompressMe.CLI.Settings.Base;
using Spectre.Console;
using Spectre.Console.Cli;

namespace CompressMe.CLI.Commands.Base;

public abstract class BaseCommand<TSettings> : AsyncCommand<TSettings>
    where TSettings : BaseSettings
{
    protected static void PrintDoneMessage(TSettings settings)
    {
        AnsiConsole.MarkupLine($"[green]Done![/] Saved to: [yellow]{settings.OutputPath!.FullName}[/]");
    }
}