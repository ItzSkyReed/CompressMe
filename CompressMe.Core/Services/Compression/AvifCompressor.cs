using CompressMe.Core.Models.Compression;
using CompressMe.Core.Services.Compression;
using NeoSolve.ImageSharp.AVIF;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;

namespace CompressMe.Core.Services.Compression;

public sealed class AvifCompressor : ImageCompressorBase<AvifCompressionOptions>
{
    public override async Task<Image> CompressAsync(FileInfo inputPath, AvifCompressionOptions options)
    {
        var image = await Image.LoadAsync<Rgba32>(inputPath.FullName);


        var encoder = new AVIFEncoder
        {
            CQLevel = options.CqLevel,
            Lossless = options.Lossless,
            SkipMetadata = options.RemoveMetadata
        };

        await SaveIfNeededAsync(image, options, encoder);

        return image;
    }
}