using System.ComponentModel;
using System.Globalization;
using SixLabors.ImageSharp.Formats.Webp;

namespace CompressMe.CLI.Converters;

internal sealed class WebpEncodingMethodConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        => sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override object ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        ArgumentNullException.ThrowIfNull(value);

        var s = value.ToString();
        if (string.IsNullOrWhiteSpace(s))
            throw new ArgumentException("Encoding Method cannot be empty.", nameof(value));

        if (!int.TryParse(s, out var intValue))
            return Enum.TryParse<WebpEncodingMethod>(s, ignoreCase: true, out var result) ? result : throw new ArgumentException($"Invalid encoding method: {s}", nameof(value));

        if (!Enum.IsDefined(typeof(WebpEncodingMethod), intValue))
            throw new InvalidEnumArgumentException(nameof(value), intValue, typeof(WebpEncodingMethod));

        return (WebpEncodingMethod)intValue;
    }
}

internal sealed class WebpEntropyPassesConverter() : RangeConverter<byte>(0, 10, "Entropy passes");

internal sealed class SpatialNoiseShapingConverter() : RangeConverter<byte>(0, 100, "Spatial noise shaping");

internal sealed class FilterStrengthConverter() : RangeConverter<byte>(0, 100, "Filter strength");