using CompressMe.Core.Interfaces.Compression;
using CompressMe.Core.Models.Base;
using CompressMe.Core.Models.Compression;
using SixLabors.ImageSharp.Formats;


namespace CompressMe.Core.Services.Compression;

using SixLabors.ImageSharp;

public abstract class ImageCompressorBase<TOptions> : ICompressor<Image, TOptions>
    where TOptions : ImageCompressionOptions
{
    public abstract Task<Image> CompressAsync(FileInfo inputPath, TOptions options);

    protected static async Task SaveIfNeededAsync(Image image, TOptions options, IImageEncoder encoder)
    {
        if (!string.IsNullOrWhiteSpace(options.OutputPath?.FullName))
            await image.SaveAsync(options.OutputPath.FullName, encoder);
    }
}