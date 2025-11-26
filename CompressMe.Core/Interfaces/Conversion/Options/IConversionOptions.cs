using CompressMe.Core.Models.Formats;

namespace CompressMe.Core.Interfaces.Conversion.Options;

public interface IConversionOptions
{
    public FileFormat TargetFormat { get; init; }

    public FileInfo? OutputPath { get; init; }
}