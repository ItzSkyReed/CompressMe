using CompressMe.Core.Interfaces;
using CompressMe.Core.Interfaces.Conversion.Options;
using CompressMe.Core.Models.Formats;

namespace CompressMe.Core.Models.Conversion;

public record ConversionOptions : IConversionOptions
{
    public FileFormat TargetFormat { get; init; }

    public FileInfo? OutputPath { get; init; } = null;
}