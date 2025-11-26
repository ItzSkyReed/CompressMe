using CompressMe.CLI.Commands.Base;
using Spectre.Console.Cli;
using CompressMe.CLI.Settings.Compression;
using CompressMe.Core.Models.Compression;
using CompressMe.Core.Services.Compression;

namespace CompressMe.CLI.Commands.Compression;

public sealed class PngCommand : BaseCompressionCommand<PngCompressionSettings>
{
    private readonly PngCompressor _compressor = new();

    public override async Task<int> ExecuteAsync(CommandContext context, PngCompressionSettings compressionSettings)
    {
        PrintSettings(compressionSettings);

        SetOutputPathIfNull(compressionSettings);

        var options = new PngCompressionOptions
        {
            FilterMethod = compressionSettings.FilterMethod,
            Interlace = compressionSettings.Interlace,
            ColorType = compressionSettings.ColorType,
            CompressionLevel = compressionSettings.CompressionLevel,
            BitDepth = compressionSettings.BitDepth,
            TransparentColor = compressionSettings.TransparentColor,


            RemoveMetadata = compressionSettings.RemoveMetadata,
            OutputPath = compressionSettings.OutputPath
        };

        await _compressor.CompressAsync(compressionSettings.InputPath, options);

        PrintDoneMessage(compressionSettings);

        return 0;
    }
}