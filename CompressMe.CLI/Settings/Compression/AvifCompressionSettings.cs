using System.ComponentModel;
using CompressMe.CLI.Converters;
using Spectre.Console.Cli;
using CompressMe.CLI.Settings.Base;
namespace CompressMe.CLI.Settings.Compression;

/// <summary>
/// CLI settings for Avif compression.
/// </summary>
public sealed class AvifCompressionSettings : BaseCompressionSettings
{
    public override string Extension { get; init; } = ".avif";

    [CommandOption("-l|--lossless")]
    [Description("Lossless encoding mode. Default: false")]
    public bool Lossless { get; init; } = false;

    [CommandOption("-q|--quality")]
    [Description("Constant quality level for AV1. Lower means higher quality, higher means more compression. Options: 0-63. Default: 18")]
    [TypeConverter(typeof(CqLevelConverter))]
    public byte CqLevel { get; init; } = 18;
}