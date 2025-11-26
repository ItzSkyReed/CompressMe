using CompressMe.Core.Interfaces.Compression.Options;

namespace CompressMe.Core.Models.Base;

public record ImageCompressionOptions: ICompressionOptions
{
    /// <summary>Should we delete photo metadata?</summary>
    public bool RemoveMetadata { get; init; } = true;

    public FileInfo? OutputPath { get; init; }
}