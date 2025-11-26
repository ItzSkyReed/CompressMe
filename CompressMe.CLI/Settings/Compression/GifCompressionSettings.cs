using System.ComponentModel;
using Spectre.Console.Cli;
using CompressMe.CLI.Settings.Base;

namespace CompressMe.CLI.Settings.Compression;

/// <summary>
/// CLI settings for Gif compression.
/// </summary>
public sealed class GifCompressionSettings : BaseCompressionSettings
{
    public override string Extension { get; init; } = ".gif";

    [CommandOption("-l|--use-local-color-table-mode")]
    [Description("Specifies whether to use a global or local color table. Defaut: false")]
    public bool UseLocalColorTableMode { get; init; } = false;
}