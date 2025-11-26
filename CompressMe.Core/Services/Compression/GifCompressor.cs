using CompressMe.Core.Models.Compression;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Gif;

namespace CompressMe.Core.Services.Compression;

public sealed class GifCompressor : ImageCompressorBase<GifCompressionOptions>
{
    public override async Task<Image> CompressAsync(FileInfo inputPath, GifCompressionOptions options)
    {
        var image = await Image.LoadAsync(inputPath.FullName);

        var encoder = new GifEncoder
        {
            ColorTableMode = options.ColorTableMode,
            SkipMetadata = options.RemoveMetadata
        };

        await SaveIfNeededAsync(image, options, encoder);

        return image;
    }
}