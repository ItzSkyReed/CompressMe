using CompressMe.CLI.Commands.Base;
using Spectre.Console.Cli;
using CompressMe.CLI.Settings.Compression;
using CompressMe.Core.Models.Compression;
using CompressMe.Core.Services.Compression;

namespace CompressMe.CLI.Commands.Compression;

public sealed class AvifCommand : BaseCompressionCommand<AvifCompressionSettings>
{
    private readonly AvifCompressor _compressor = new();

    public override async Task<int> ExecuteAsync(CommandContext context, AvifCompressionSettings compressionSettings)
    {
        PrintSettings(compressionSettings);

        SetOutputPathIfNull(compressionSettings);

        var options = new AvifCompressionOptions
        {
            CqLevel = compressionSettings.CqLevel,
            Lossless = compressionSettings.Lossless,
            RemoveMetadata = compressionSettings.RemoveMetadata,
            OutputPath = compressionSettings.OutputPath
        };

        await _compressor.CompressAsync(compressionSettings.InputPath, options);

        PrintDoneMessage(compressionSettings);

        return 0;
    }
}