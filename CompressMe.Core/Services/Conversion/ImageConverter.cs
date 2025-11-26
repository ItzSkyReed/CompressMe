using CompressMe.Core.Interfaces;
using CompressMe.Core.Interfaces.Conversion;
using CompressMe.Core.Interfaces.Conversion.Options;
using CompressMe.Core.Models.Formats;
using NeoSolve.ImageSharp.AVIF;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Bmp;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Webp;


namespace CompressMe.Core.Services.Conversion;

public class ImageConverter : IConverter<Image>
{
    public async Task<Image> ConvertAsync(FileInfo inputFile, IConversionOptions options)
    {
        var image = await Image.LoadAsync(inputFile.FullName);

        IImageEncoder encoder = options.TargetFormat switch
        {
            FileFormat.Png => new PngEncoder(),
            FileFormat.Jpeg => new JpegEncoder(),
            FileFormat.Webp => new WebpEncoder(),
            FileFormat.Gif => new GifEncoder(),
            FileFormat.Avif => new AVIFEncoder(),
            _ => throw new NotSupportedException($"Unsupported format: {options.TargetFormat}")
        };

        if (options.OutputPath != null)
            await image.SaveAsync(options.OutputPath.FullName, encoder);

        return image; // клонируем, чтобы не изменять оригинал
    }
}