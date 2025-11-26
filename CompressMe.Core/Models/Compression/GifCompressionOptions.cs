using CompressMe.Core.Models.Base;
using SixLabors.ImageSharp.Formats.Gif;

namespace CompressMe.Core.Models.Compression;

public record GifCompressionOptions : ImageCompressionOptions
{
    /// <summary>Specifies whether to use a global or local color table.</summary>
    public GifColorTableMode? ColorTableMode { get; init; } = GifColorTableMode.Global;
}