using System.ComponentModel;
using CompressMe.CLI.Converters;
using Spectre.Console.Cli;
using SixLabors.ImageSharp.Formats.Png;
using CompressMe.CLI.Settings.Base;
using SixLabors.ImageSharp;

namespace CompressMe.CLI.Settings.Compression;

/// <summary>
/// CLI settings for PNG compression.
/// </summary>
public sealed class PngCompressionSettings : BaseCompressionSettings
{
    public override string Extension { get; init; } = ".png";

    private const string FilterMethodDescription = $"PNG filter method. Options: " +
                                                   $"{nameof(PngFilterMethod.None)}, " +
                                                   $"{nameof(PngFilterMethod.Sub)}, " +
                                                   $"{nameof(PngFilterMethod.Up)}, " +
                                                   $"{nameof(PngFilterMethod.Average)}, " +
                                                   $"{nameof(PngFilterMethod.Paeth)}, " +
                                                   $"{nameof(PngFilterMethod.Adaptive)}." +
                                                   $"Default: {nameof(PngFilterMethod.Adaptive)}";

    private const string ColorTypeDescription = $"PNG color type. Options: {nameof(PngColorType.Grayscale)} (0), " +
                                                $"{nameof(PngColorType.Rgb)} (2), " +
                                                $"{nameof(PngColorType.Palette)} (3), " +
                                                $"{nameof(PngColorType.GrayscaleWithAlpha)} (4), " +
                                                $"{nameof(PngColorType.RgbWithAlpha)} (6). " +
                                                $"Default: {nameof(PngColorType.RgbWithAlpha)} (6).";

    [CommandOption("-l|--level")]
    [Description("The level of the image to compress. Options: 0-9. Default: 6.")]
    [TypeConverter(typeof(PngCompressionLevelConverter))]
    public PngCompressionLevel CompressionLevel { get; init; } = PngCompressionLevel.DefaultCompression;

    [CommandOption("-f|--filter-method")]
    [Description(FilterMethodDescription)]
    [TypeConverter(typeof(PngFilterMethodConverter))]
    public PngFilterMethod FilterMethod { get; init; } = PngFilterMethod.Adaptive;


    [CommandOption("-d|--bit-depth")]
    [Description("PNG bit depth. Options: 1, 2, 4, 8, 16. Default: 8")]
    [TypeConverter(typeof(PngBitDepthConverter))]
    public PngBitDepth BitDepth { get; init; } = PngBitDepth.Bit8;

    [CommandOption("-t|--color-type")]
    [Description(ColorTypeDescription)]
    [TypeConverter(typeof(PngColorTypeConverter))]
    public PngColorType ColorType { get; init; } = PngColorType.RgbWithAlpha;

    [CommandOption("-i|--interlace")]
    [Description("Enable interlacing for the image. Default: false")]
    public bool Interlace { get; init; } = false;

    [CommandOption("-c|--transparent-color")]
    [Description("Default transparent color. Supported formats: HEX (#RRGGBB), RGB (e.g., 100, 125, 200), or color name (e.g., white, black).")]
    [TypeConverter(typeof(ImageSharpColorConverter))]
    public Color? TransparentColor { get; init; } = null;
}