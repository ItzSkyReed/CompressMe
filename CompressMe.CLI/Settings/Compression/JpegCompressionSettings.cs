using System.ComponentModel;
using CompressMe.CLI.Converters;
using Spectre.Console.Cli;
using CompressMe.CLI.Settings.Base;
using SixLabors.ImageSharp.Formats.Jpeg;

namespace CompressMe.CLI.Settings.Compression;

/// <summary>
/// CLI settings for Jpeg compression.
/// </summary>
public sealed class JpegCompressionSettings : BaseCompressionSettings
{
    public override string Extension { get; init; } = ".jpg";

    private const string JpegEncodingColorDescription =
        $"JPEG color type. Options: " +
        $"{nameof(JpegEncodingColor.YCbCrRatio420)} (YCbCr 4:2:0), " +
        $"{nameof(JpegEncodingColor.YCbCrRatio444)} (YCbCr 4:4:4), " +
        $"{nameof(JpegEncodingColor.YCbCrRatio422)} (YCbCr 4:2:2), " +
        $"{nameof(JpegEncodingColor.YCbCrRatio411)} (YCbCr 4:1:1), " +
        $"{nameof(JpegEncodingColor.YCbCrRatio410)} (YCbCr 4:1:0), " +
        $"{nameof(JpegEncodingColor.Luminance)} (Luminance), " +
        $"{nameof(JpegEncodingColor.Rgb)} (RGB), " +
        $"{nameof(JpegEncodingColor.Cmyk)} (CMYK), " +
        $"{nameof(JpegEncodingColor.Ycck)} (YCCK). " +
        $"Default: {nameof(JpegEncodingColor.YCbCrRatio420)}.";

    [CommandOption("-q|--quality")]
    [Description("JPEG quality level (0-100). Default: 75.")]
    [TypeConverter(typeof(QualityConverter))]
    public byte Quality { get; init; } = 75;


    [CommandOption("-i|--interleaved")]
    [Description("Interleaved encoding mode. Default: true")]
    public bool Interleaved { get; init; } = true;

    [CommandOption("-e|--encoding-color")]
    [Description(JpegEncodingColorDescription)]
    [TypeConverter(typeof(JpegEncodingColorConverter))]
    public JpegEncodingColor ColorType { get; init; } = JpegEncodingColor.YCbCrRatio420;
}