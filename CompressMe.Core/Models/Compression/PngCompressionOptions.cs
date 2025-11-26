using CompressMe.Core.Models.Base;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Png;

namespace CompressMe.Core.Models.Compression;

public record PngCompressionOptions : ImageCompressionOptions
{
    /// <summary>DEFLATE compression level: 0–9</summary>
    public PngCompressionLevel CompressionLevel { get; init; } = PngCompressionLevel.DefaultCompression;

    /// <summary>Pixel row filtering method</summary>
    public PngFilterMethod FilterMethod { get; init; } = PngFilterMethod.Adaptive;

    /// <summary>Color depth (1, 2, 4, 8, or 16)</summary>
    public PngBitDepth BitDepth { get; init; } = PngBitDepth.Bit8;

    /// <summary>Color type (Grayscale, RGB, RGBA, Palette)</summary>
    public PngColorType ColorType { get; init; } = PngColorType.RgbWithAlpha;

    /// <summary>Enable Adam7 interlacing</summary>
    public bool Interlace { get; init; } = false;

    /// <summary>Optional: transparent color</summary>
    public Color? TransparentColor { get; init; } = null;
}