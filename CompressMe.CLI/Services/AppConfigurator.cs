using CompressMe.CLI.Commands.Compression;
using CompressMe.CLI.Commands.Conversion;
using Spectre.Console.Cli;


namespace CompressMe.CLI.Services;

public static class AppConfigurator
{
    public static void Configure(CommandApp app)
    {
        app.Configure(config =>
        {
            //config.PropagateExceptions();


            config.AddBranch("compress", compress =>
            {
                compress.AddCommand<JpegCommand>("jpeg");
                compress.AddCommand<PngCommand>("png");
                compress.AddCommand<WebpCommand>("webp");
                compress.AddCommand<AvifCommand>("avif");
            });
            config.AddCommand<ConversionCommand>("convert")
                .WithDescription("Convert an image to another format");
        });
    }
}