using Microsoft.Extensions.Logging;
namespace Tracking.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddSingleton<LocationShareService>();
        builder.Services.AddSingleton<MainPage>();
        return builder.Build();
    }
}
