using CompressMe.CLI.Commands.Base;
using Spectre.Console.Cli;
using CompressMe.CLI.Settings.Compression;
using CompressMe.Core.Models.Compression;
using CompressMe.Core.Services.Compression;

namespace CompressMe.CLI.Commands.Compression;

public sealed class JpegCommand : BaseCompressionCommand<JpegCompressionSettings>
{
    private readonly JpegCompressor _compressor = new();

    public override async Task<int> ExecuteAsync(CommandContext context, JpegCompressionSettings compressionSettings)
    {
        PrintSettings(compressionSettings);

        SetOutputPathIfNull(compressionSettings);

        var options = new JpegCompressionOptions
        {
            Interleaved = compressionSettings.Interleaved,
            Quality = compressionSettings.Quality,
            RemoveMetadata = compressionSettings.RemoveMetadata,
            ColorType = compressionSettings.ColorType,
            OutputPath = compressionSettings.OutputPath
        };

        await _compressor.CompressAsync(compressionSettings.InputPath, options);

        PrintDoneMessage(compressionSettings);

        return 0;
    }
}