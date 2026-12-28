using Avalonia;
using TaskManager.Infrastructure.Services;

namespace TaskManager.Desktop;

internal static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        TaskSettings settings;

        try
        {
            settings = TaskSettings.Load(args);
        }
        catch (TaskConfigurationException ex)
        {
            var errorApp = AppBuilder.Configure(() => new App { StartupError = ex.Message });
            return ConfigurePlatform(errorApp).StartWithClassicDesktopLifetime(args);
        }

        var builder = ConfigurePlatform(AppBuilder.Configure(() => new App { Settings = settings }));

        if (settings.IsDevelopment)
        {
            builder.WithDeveloperTools();
        }

        return builder.StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp() =>
        ConfigurePlatform(AppBuilder.Configure<App>());

    private static AppBuilder ConfigurePlatform(AppBuilder builder) =>
        builder.UsePlatformDetect()
	        .WithInterFont()
            .LogToTrace();
}
