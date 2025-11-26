using System.ComponentModel;
using CompressMe.CLI.Converters;
using CompressMe.CLI.Settings.Base;
using Spectre.Console.Cli;

namespace CompressMe.CLI.Settings.Convertion;

/// <summary>
/// Base settings for commands that accept input and optional output paths.
/// </summary>
public abstract class ConvertionSettings : BaseSettings
{

    [CommandOption("-e|--extension")]
    [TypeConverter(typeof(FileExtensionConverter))]
    public override string? Extension { get; init; }

}