using CompressMe.Core.Interfaces.Compression;
using CompressMe.Core.Models.Base;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;

namespace CompressMe.Core.Models.Compression;

public record JpegCompressionOptions : ImageCompressionOptions
{
    /// <summary>
    /// JPEG compression quality level (1–100).
    /// Lower values produce higher compression and smaller file size,
    /// higher values produce better quality and larger files.
    /// Default is 75.
    /// </summary>
    public byte Quality { get; init; } = 75;

    /// <summary>
    /// Interleaved encoding mode.
    /// If true, all color components (Y, Cb, Cr) are encoded in a single scan.
    /// If false, each color component is encoded in separate scans.
    /// Default is true (standard behavior).
    /// </summary>
    public bool Interleaved { get; init; } = true;

    /// <summary>
    /// JPEG color encoding type.
    /// Default is <see cref="JpegEncodingColor.YCbCrRatio420"/>,
    /// which is standard for typical photographs and web images.
    /// </summary>
    public JpegEncodingColor ColorType { get; init; } = JpegEncodingColor.YCbCrRatio420;
}