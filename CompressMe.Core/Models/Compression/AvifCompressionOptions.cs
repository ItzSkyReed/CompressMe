using CompressMe.Core.Models.Base;

namespace CompressMe.Core.Models.Compression;

public record AvifCompressionOptions : ImageCompressionOptions
{
    /// <summary>
    /// Enables or disables lossless encoding.
    /// </summary>
    public bool Lossless { get; init; } = false;

    /// <summary>
    /// Constant quality level for AV1 (0–63). Lower means higher quality, higher means more compression.
    /// Typical range: 15–35.
    /// </summary>
    public int CqLevel { get; init; } = 18;
}