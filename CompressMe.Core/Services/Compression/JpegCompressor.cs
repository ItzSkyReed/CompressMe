using CompressMe.Core.Models.Compression;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.PixelFormats;

namespace CompressMe.Core.Services.Compression;

public sealed class JpegCompressor : ImageCompressorBase<JpegCompressionOptions>
{
    public override async Task<Image> CompressAsync(FileInfo inputPath, JpegCompressionOptions options)
    {
        var image = await Image.LoadAsync<Rgb24>(inputPath.FullName);

        var encoder = new JpegEncoder
        {
            Quality = options.Quality,
            ColorType = options.ColorType,
            Interleaved = options.Interleaved,
            SkipMetadata = options.RemoveMetadata
        };

        await SaveIfNeededAsync(image, options, encoder);

        return image;
    }
}