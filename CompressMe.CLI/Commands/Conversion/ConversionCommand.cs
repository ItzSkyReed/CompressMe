using CompressMe.CLI.Commands.Base;
using CompressMe.CLI.Settings.Base;
using CompressMe.Core.Models.Conversion;
using Spectre.Console.Cli;
using CompressMe.Core.Services.Conversion;
using CompressMe.Core.Utils;

namespace CompressMe.CLI.Commands.Conversion;

public sealed class ConversionCommand : BaseCommand<BaseSettings>
{
    private readonly ImageConverter _converter = new();

    public override async Task<int> ExecuteAsync(CommandContext context, BaseSettings compressionSettings)
    {
        SetOutputPathIfNull(compressionSettings);

        ConversionOptions options = new()
        {
            TargetFormat = FileHelper.GetFormatFromExtension(compressionSettings.Extension!),
            OutputPath = compressionSettings.OutputPath
        };

        await _converter.ConvertAsync(compressionSettings.InputPath, options);

        PrintDoneMessage(compressionSettings);

        return 0;
    }

    private static void SetOutputPathIfNull(BaseSettings settings)
    {
        if (settings.OutputPath is not null)
            return;

        var outputName = $"{Path.GetFileNameWithoutExtension(settings.InputPath.Name)}_compressed{settings.Extension}";
        settings.OutputPath = new FileInfo(Path.Combine(settings.InputPath.DirectoryName!, outputName));
    }
}