using CompressMe.Core.Models.Compression;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;

namespace CompressMe.Core.Services.Compression;

public sealed class PngCompressor : ImageCompressorBase<PngCompressionOptions>
{
    public override async Task<Image> CompressAsync(FileInfo inputPath, PngCompressionOptions options)
    {
        var image = await Image.LoadAsync<Rgba32>(inputPath.FullName);

        // Обработка прозрачного цвета
        if (options.TransparentColor.HasValue)
        {
            var fillColor = options.TransparentColor.Value.ToPixel<Rgba32>();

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

        var encoder = new PngEncoder
        {
            CompressionLevel = options.CompressionLevel,
            FilterMethod = options.FilterMethod,
            BitDepth = options.BitDepth,
            ColorType = options.ColorType,
            InterlaceMethod = options.Interlace ? PngInterlaceMode.Adam7 : PngInterlaceMode.None,
            SkipMetadata = options.RemoveMetadata
        };

        await SaveIfNeededAsync(image, options, encoder);

        return image;
    }
}