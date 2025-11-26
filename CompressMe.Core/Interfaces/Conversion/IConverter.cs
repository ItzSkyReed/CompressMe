using CompressMe.Core.Interfaces.Conversion.Options;

namespace CompressMe.Core.Interfaces.Conversion;

public interface IConverter<TResult>
{
    Task<TResult> ConvertAsync(FileInfo inputPath, IConversionOptions options);
}