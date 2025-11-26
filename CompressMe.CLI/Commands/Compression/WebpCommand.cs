using CompressMe.CLI.Commands.Base;
using Spectre.Console.Cli;
using CompressMe.CLI.Settings.Compression;
using CompressMe.Core.Models.Compression;
using CompressMe.Core.Services.Compression;

namespace CompressMe.CLI.Commands.Compression;

public sealed class WebpCommand : BaseCompressionCommand<WebpCompressionSettings>
{
    private readonly WebpCompressor _compressor = new();

    public override async Task<int> ExecuteAsync(CommandContext context, WebpCompressionSettings compressionSettings)
    {
        PrintSettings(compressionSettings);

        SetOutputPathIfNull(compressionSettings);

        var options = new WebpCompressionOptions
        {
            UseAlphaCompression = compressionSettings.UseAlphaCompression,
            SpatialNoiseShaping = compressionSettings.SpatialNoiseShaping,
            FilterStrength = compressionSettings.FilterStrength,
            TransparentColor = compressionSettings.TransparentColor,
            EntropyPasses = compressionSettings.EntropyPasses,
            Lossless = compressionSettings.Lossless,
            EnableAlpha = compressionSettings.EnableAlpha,
            Quality = compressionSettings.Quality,
            RemoveMetadata = compressionSettings.RemoveMetadata,
            OutputPath = compressionSettings.OutputPath
        };

        await _compressor.CompressAsync(compressionSettings.InputPath, options);

        PrintDoneMessage(compressionSettings);

        return 0;
    }
}