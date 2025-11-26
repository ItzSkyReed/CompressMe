using System.ComponentModel;
using System.Globalization;
using SixLabors.ImageSharp.Formats.Png;

namespace CompressMe.CLI.Converters;

internal sealed class PngCompressionLevelConverter() : RangeConverter<byte>(0, 9, "Compression level");

internal sealed class PngFilterMethodConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        => sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        var s = value.ToString();
        if (string.IsNullOrWhiteSpace(s))
            throw new Exception("Filter method cannot be empty.");

        if (int.TryParse(s, out var v))
            return (PngFilterMethod)v;

        return Enum.Parse<PngFilterMethod>(s, true);
    }
}

internal sealed class PngBitDepthConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        => sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override object ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        ArgumentNullException.ThrowIfNull(value);

        var s = value.ToString();
        if (string.IsNullOrWhiteSpace(s))
            throw new ArgumentException("Bit depth cannot be empty.", nameof(value));

        if (!int.TryParse(s, out var intValue))
            return Enum.TryParse<PngBitDepth>(s, ignoreCase: true, out var result) ?
                result : throw new ArgumentException($"Invalid bit depth: {s}", nameof(value));


        if (!Enum.IsDefined(typeof(PngBitDepth), intValue))
            throw new InvalidEnumArgumentException(nameof(value), intValue, typeof(PngBitDepth));

        return (PngBitDepth)intValue;
    }
}

internal sealed class PngColorTypeConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        => sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        var s = value.ToString();
        if (string.IsNullOrWhiteSpace(s))
            throw new Exception("Color type cannot be empty.");

        if (int.TryParse(s, out var v))
            return (PngColorType)v;

        return Enum.Parse<PngColorType>(s, true);
    }
}