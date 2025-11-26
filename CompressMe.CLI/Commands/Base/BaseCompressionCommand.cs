using System.Reflection;
using CompressMe.CLI.Settings.Base;
using Spectre.Console;
using Spectre.Console.Cli;

namespace CompressMe.CLI.Commands.Base;

public abstract class BaseCompressionCommand<TSettings> : BaseCommand<TSettings>
    where TSettings : BaseCompressionSettings
{
    public abstract override Task<int> ExecuteAsync(CommandContext context, TSettings settings);

    protected static void PrintSettings<T>(T settings, string title = "Compression settings")
        where T : BaseSettings
    {
        var type = settings.GetType();
        AnsiConsole.MarkupLine($"[green]{title}:[/]");

        var properties = type
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(p => p.GetCustomAttribute<CommandOptionAttribute>() != null)
            .ToList();

        foreach (var prop in properties)
        {
            var value = prop.GetValue(settings);

            var formattedValue = value switch
            {
                null => "[grey70]null[/]",
                Enum e => $"[yellow]{FormatEnum(e)}[/]",
                _ => $"[yellow]{value}[/]"
            };

            AnsiConsole.MarkupLine($" • {prop.Name}: {formattedValue}");
        }
    }

    protected static void SetOutputPathIfNull(TSettings settings)
    {
        if (settings.OutputPath is not null)
            return;

        var outputName = $"{Path.GetFileNameWithoutExtension(settings.InputPath.Name)}_compressed{settings.Extension}";
        settings.OutputPath = new FileInfo(Path.Combine(settings.InputPath.DirectoryName!, outputName));
    }

    private static string FormatEnum(Enum e)
    {
        var name = e.ToString();
        var numericValue = Convert.ToInt32(e);

        // Check if the enum name ends with a digit
        if (char.IsDigit(name[^1]))
        {
            var lastDigit = name[^1] - '0';

            // If numeric value equals the digit, return numeric value as string
            if (numericValue == lastDigit && numericValue != 0)
                return numericValue.ToString();

            // Otherwise, just return the name as is (no formatting)
            return name;
        }

        // Split PascalCase into words and lowercase all except first letter
        var sb = new System.Text.StringBuilder();
        for (var i = 0; i < name.Length; i++)
        {
            var c = name[i];
            if (char.IsUpper(c) && i != 0)
            {
                sb.Append(' '); // add space before uppercase letter (except first)
                sb.Append(char.ToLower(c)); // lowercase it
            }
            else
            {
                sb.Append(c); // first letter or non-uppercase
            }
        }

        return sb.ToString();
    }
}