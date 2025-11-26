using System.ComponentModel;
using CompressMe.CLI.Converters;
using Spectre.Console.Cli;

namespace CompressMe.CLI.Settings.Base;

/// <summary>
/// Base settings for commands that accept input and optional output paths.
/// </summary>
public abstract class BaseSettings : CommandSettings
{
    public abstract string? Extension { get; init; }

    [CommandArgument(0, "<input>")]
    [TypeConverter(typeof(FileInfoConverter))]
    public required FileInfo InputPath { get; init; }

    [CommandArgument(1, "[output]")]
    [TypeConverter(typeof(FileInfoConverter))]
    public FileInfo? OutputPath { get; set; }
}