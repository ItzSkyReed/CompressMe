using CompressMe.Core.Models.Base;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;

namespace CompressMe.Core.Models.Compression;

public record WebpCompressionOptions : ImageCompressionOptions
{
    /// <summary>
    /// Compression quality for WebP (0–100).
    /// Lower values produce higher compression and smaller file size,
    /// higher values produce better quality.
    /// Default is 75.
    /// </summary>
    public int Quality { get; init; } = 75;

    /// <summary>
    /// Whether to use lossy (true) or lossless (false) compression.
    /// Default is false (lossy).
    /// </summary>
    public bool Lossless { get; init; } = false;

    /// <summary>
    /// Enable or disable alpha channel support (transparency).
    /// Default is true.
    /// </summary>
    public bool EnableAlpha { get; init; } = true;

    /// <summary>
    /// Enable or disable alpha channel compression.
    /// Only relevant if <see cref="EnableAlpha"/> is true.
    /// Default is true.
    /// </summary>
    public bool UseAlphaCompression { get; init; } = true;

    /// <summary>
    /// Optional: background color used to replace fully transparent pixels.
    /// Only applied when <see cref="EnableAlpha"/> is true and image has transparency.
    /// Default is null (no replacement).
    /// </summary>
    public Color? TransparentColor { get; init; } = null;

    /// <summary>
    /// WebP encoding method / quality-speed trade-off.
    /// Range: 0 (fastest) to 6 (slowest but best compression).
    /// Default is Level4.
    /// </summary>
    public WebpEncodingMethod EncodingMethod { get; init; } = WebpEncodingMethod.Level4;

    /// <summary>
    /// Number of entropy analysis passes (1–10). Default is 1.
    /// </summary>
    public byte EntropyPasses { get; init; } = 4;

    /// <summary>
    /// Strength of spatial noise shaping (0–100). Default is 50.
    /// </summary>
    public byte SpatialNoiseShaping { get; init; } = 50;

    /// <summary>
    /// Strength of the deblocking filter (0–100). Default is 60.
    /// </summary>
    public byte FilterStrength { get; init; } = 60;
}