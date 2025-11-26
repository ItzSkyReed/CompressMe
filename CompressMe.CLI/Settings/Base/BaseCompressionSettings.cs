using System.ComponentModel;
using CompressMe.CLI.Converters;
using Spectre.Console.Cli;

namespace CompressMe.CLI.Settings.Base;

/// <summary>
/// Base settings for commands that accept input and optional output paths.
/// </summary>
public abstract class BaseCompressionSettings : BaseSettings
{

    [CommandOption("-r|--remove-metadata")]
    [Description("Removes metadata from image. Default: false")]
    public bool RemoveMetadata { get; init; } = false;
}