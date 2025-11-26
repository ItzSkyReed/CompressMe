using CompressMe.Core.Interfaces.Compression.Options;

namespace CompressMe.Core.Interfaces.Compression;

public interface ICompressor<TResult, in TOptions> where TOptions : ICompressionOptions
{
    Task<TResult> CompressAsync(FileInfo inputPath, TOptions options);
}