using System.ComponentModel;
using System.Globalization;
using SixLabors.ImageSharp.Formats.Webp;

namespace CompressMe.CLI.Converters;


internal sealed class CqLevelConverter() : RangeConverter<byte>(0, 63, "Cq Level");
