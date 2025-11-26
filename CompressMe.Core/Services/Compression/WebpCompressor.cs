using CompressMe.Core.Models.Compression;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.PixelFormats;

namespace CompressMe.Core.Services.Compression;

public sealed class WebpCompressor : ImageCompressorBase<WebpCompressionOptions>
{
    public override async Task<Image> CompressAsync(FileInfo inputPath, WebpCompressionOptions options)
    {
        var image = await Image.LoadAsync<Rgba32>(inputPath.FullName);

        // Flatten transparency if TransparentColor is provided
        if (options is { EnableAlpha: true, TransparentColor: { } bgColor })
        {
            var fillColor = bgColor.ToPixel<Rgba32>();
            image.ProcessPixelRows(row =>
            {
                for (var y = 0; y < row.Height; y++)
                {
                    var pixelRow = row.GetRowSpan(y);
                    for (var x = 0; x < pixelRow.Length; x++)
                    {
                        if (pixelRow[x].A == 0)
                            pixelRow[x] = fillColor;
                    }
                }
            });
        }

        var encoder = new WebpEncoder
        {
            FileFormat = options.Lossless ? WebpFileFormatType.Lossless : WebpFileFormatType.Lossy,
            Quality = options.Quality,
            Method = options.EncodingMethod,
            UseAlphaCompression = options.UseAlphaCompression,
            EntropyPasses = options.EntropyPasses,
            SpatialNoiseShaping = options.SpatialNoiseShaping,
            FilterStrength = options.FilterStrength,
            SkipMetadata = options.RemoveMetadata
        };

        await SaveIfNeededAsync(image, options, encoder);

        return image;
    }
}