using CompressMe.Core.Models.Formats;

namespace CompressMe.Core.Utils;

public class FileHelper
{
    public static FileFormat GetFormatFromExtension(in string ext)
    {
        return ext.ToLower() switch
        {
            ".png" => FileFormat.Png,
            ".jpg" or ".jpeg" or ".jpe" or ".jfif" => FileFormat.Jpeg,
            ".webp" => FileFormat.Webp,
            ".gif" => FileFormat.Gif,
            ".avif" => FileFormat.Avif,
            _ => throw new NotSupportedException($"Unsupported extension: {ext}")
        };
    }
}