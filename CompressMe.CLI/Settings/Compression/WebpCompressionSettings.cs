using System.ComponentModel;
using CompressMe.CLI.Converters;
using Spectre.Console.Cli;
using CompressMe.CLI.Settings.Base;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;

namespace CompressMe.CLI.Settings.Compression;

/// <summary>
/// CLI settings for Webp compression.
/// </summary>
public sealed class WebpCompressionSettings : BaseCompressionSettings
{
    public override string Extension { get; init; } = ".webp";

    [CommandOption("-q|--quality")]
    [Description("Webp quality level (0-100). Default: 75. Ignored if lossless mode is enabled")]
    [TypeConverter(typeof(QualityConverter))]
    public byte Quality { get; init; } = 75;

    [CommandOption("-l|--lossless")]
    [Description("Lossless encoding mode. Default: false")]
    public bool Lossless { get; init; } = false;

    [CommandOption("-a|--alpha")]
    [Description("Alpha channel enabling. Default: true")]
    public bool EnableAlpha { get; init; } = true;


    [CommandOption("-c|--alpha-compression")]
    [Description("Enable or disable alpha channel compression. Default: true")]
    public bool UseAlphaCompression { get; init; } = true;

    [CommandOption("-t|--transparent-color")]
    [Description("Default transparent color. Supported formats: HEX (#RRGGBB), RGB (e.g., 100, 125, 200), or color name (e.g., white, black).")]
    [TypeConverter(typeof(ImageSharpColorConverter))]
    public Color? TransparentColor { get; init; } = null;


    [CommandOption("-e|--encoding-method")]
    [Description("WebP encoding method / quality-speed trade-off. Options: 0-6, Default: 4")]
    [TypeConverter(typeof(WebpEncodingMethodConverter))]
    public WebpEncodingMethod EncodingMethod { get; init; } = WebpEncodingMethod.Level4;


    [CommandOption("-p|--entropy-passes")]
    [Description("Number of entropy analysis passes (1–10). Options: 0-10, Default: 4")]
    [TypeConverter(typeof(WebpEntropyPassesConverter))]
    public byte EntropyPasses { get; init; } = 4;


    [CommandOption("-n|--spatial-noise-shaping")]
    [Description("Spatial noise shaping (1–100). Options: 0-100, Default: 50")]
    [TypeConverter(typeof(SpatialNoiseShapingConverter))]
    public byte SpatialNoiseShaping { get; init; } = 50;


    [CommandOption("-f|--filter-strength")]
    [Description("Strength of the deblocking filter (0–100). Options: 0-100, Default: 60")]
    [TypeConverter(typeof(FilterStrengthConverter))]
    public byte FilterStrength { get; init; } = 60;
}