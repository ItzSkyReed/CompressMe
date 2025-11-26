using System.ComponentModel;
using System.Globalization;
using System.Text.RegularExpressions;
using SixLabors.ImageSharp;

namespace CompressMe.CLI.Converters;

internal sealed partial class ImageSharpColorConverter : TypeConverter
{
    [GeneratedRegex(@"\(?\s*(\d{1,3})\s*,\s*(\d{1,3})\s*,\s*(\d{1,3})\s*\)?", RegexOptions.IgnoreCase)]
    private static partial Regex RgbRegex();

    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        => sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override object ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        var s = value.ToString();
        if (string.IsNullOrWhiteSpace(s))
            throw new Exception("Color value cannot be empty.");

        // #HEX
        if (s.StartsWith('#'))
            return Color.ParseHex(s);

        // Attempt to parse "rgb(100, 150, 200)", "100, 150, 200", "(100, 150, 200)"
        var match = RgbRegex().Match(s);

        if (!match.Success)
            return Color.TryParse(s, out var color) ? color : throw new Exception($"Invalid color: {s}");

        var r = byte.Parse(match.Groups[1].Value);
        var g = byte.Parse(match.Groups[2].Value);
        var b = byte.Parse(match.Groups[3].Value);

        return Color.FromRgb(r, g, b);
    }
}

internal abstract class RangeConverter<T>(int min, int max, string name) : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        => sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override object ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        var s = value.ToString() ?? throw new ArgumentException($"{name} cannot be null.", nameof(value));

        if (!int.TryParse(s, NumberStyles.Integer, culture, out var intValue))
            throw new ArgumentException($"{name} must be an integer ({min}-{max}) or a valid enum name.", nameof(value));

        if (intValue < min || intValue > max)
            throw new ArgumentOutOfRangeException(nameof(value), $"{name} must be between {min} and {max}.");

        return (T)Convert.ChangeType(intValue, typeof(T), culture);
    }
}

/// <summary>
/// Converts string arguments to FileInfo objects for Spectre.Console CLI.
/// </summary>
public sealed class FileInfoConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
    {
        return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
    }

    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        if (value is not string path)
            return base.ConvertFrom(context, culture, value);

        // Normalize path — expand ~ and environment variables
        path = Environment.ExpandEnvironmentVariables(path.Trim());

        return new FileInfo(path);
    }
}

internal sealed class FileExtensionConverter : TypeConverter
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".jfif", ".jpe", ".png", ".webp", ".gif", ".avif"];

    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        => sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override object ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        var s = value.ToString()?.Trim() ?? throw new ArgumentNullException(nameof(value), "Extension cannot be null.");

        var ext = s.StartsWith('.') ? s.ToLowerInvariant() : '.' + s.ToLowerInvariant();

        if (AllowedExtensions.Contains(ext)) return ext;

        var allowed = string.Join(", ", AllowedExtensions);
        throw new ArgumentException($"Extension must be one of the following: {allowed}", nameof(value));
    }
}

internal sealed class QualityConverter() : RangeConverter<byte>(0, 100, "Quality");