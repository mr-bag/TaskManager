using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TaskManager.Desktop.ViewModels;
using TaskManager.Desktop.Views;
using TaskManager.Infrastructure.Services;

namespace TaskManager.Desktop;

public partial class App : Application
{
    internal TaskSettings Settings { get; init; }

    internal string StartupError { get; init; } = string.Empty;

    public override void Initialize() => 
        AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            InitializeDesktop(desktop);
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void InitializeDesktop(IClassicDesktopStyleApplicationLifetime desktop)
    {
        if (Settings == null)
        {
            ShowConfigurationError(desktop, StartupError);
            return;
        }

        var provider = CreateServiceProvider(Settings);

        var viewModel = provider.GetRequiredService<MainViewModel>();

        RegisterExceptionHandlers(provider.GetRequiredService<ILogger<App>>(), desktop);

        desktop.MainWindow = new MainWindow { DataContext = viewModel };

        desktop.Exit += (_, _) => { provider.Dispose(); };
    }

    private static void ShowConfigurationError(IClassicDesktopStyleApplicationLifetime desktop, string message)
    {
        Console.Error.WriteLine(message);

        desktop.MainWindow = CreateErrorWindow(message);

        desktop.Exit += (_, e) => { e.ApplicationExitCode = 1; };
    }

    private static ServiceProvider CreateServiceProvider(TaskSettings settings)
    {
        var services = new ServiceCollection();

        services.AddLogging(logging =>
        {
            logging.AddConsole();
            logging.SetMinimumLevel(settings.MinimumLevel);
        });

        services.SetupDatabase(settings.ConnectionString);
        services.AddSingleton<MainViewModel>();

        return services.BuildServiceProvider(validateScopes: true);
    }

    private static Window CreateErrorWindow(string message)
    {
        return new Window
        {
            Title = "TaskManager — ошибка конфигурации",
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            Width = 480,
            SizeToContent = SizeToContent.Height,
            Content = new TextBlock
            {
                Margin = new Thickness(24),
                TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                Text = message + "\n\nИсправьте настройки и запустите приложение снова."
            }
        };
    }

    private static void RegisterExceptionHandlers(ILogger<App> logger, IClassicDesktopStyleApplicationLifetime desktop)
    {
        void OnUiError(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            logger.LogCritical(e.Exception, "Необработанная ошибка интерфейса");
        }

        void OnTaskError(object sender, UnobservedTaskExceptionEventArgs e)
        {
            logger.LogError(e.Exception, "Необработанная ошибка фоновой задачи");
            e.SetObserved();
        }

        Dispatcher.UIThread.UnhandledException += OnUiError;
        TaskScheduler.UnobservedTaskException += OnTaskError;

        desktop.Exit += (_, _) =>
        {
            Dispatcher.UIThread.UnhandledException -= OnUiError;
            TaskScheduler.UnobservedTaskException -= OnTaskError;
        };
    }
}
