using System.ComponentModel;
using System.Globalization;
using SixLabors.ImageSharp.Formats.Jpeg;

namespace CompressMe.CLI.Converters;

internal sealed class JpegEncodingColorConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        => sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override object ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        var s = value.ToString();

        return string.IsNullOrWhiteSpace(s) ? throw new Exception("Filter method cannot be empty.") : Enum.Parse<JpegEncodingColor>(s, true);
    }
}