using Entity.Services;
using ESBPos.Services;
using ESBPos.Shared.Services;
using Microsoft.Extensions.Logging;

namespace ESBPos
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            // Add device-specific services used by the ESBPos.Shared project
            builder.Services.AddSingleton<IFormFactor, FormFactor>();

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            // Register database service as singleton
            builder.Services.AddSingleton<ILocalDatabaseService, LocalDatabaseService>();

            return builder.Build();
        }
    }
}
