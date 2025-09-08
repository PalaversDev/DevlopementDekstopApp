using System;
using Avalonia;
using Avalonia.ReactiveUI;
using Palavers.Desktop.Service;

namespace Palavers.Desktop;

sealed class Program
{
    public static FileServices FileServices;
    public static LoggersServices LoggersServices;
    public static RealTimeServices RealTimeServices;
    public static HttpServices HttpServices;
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        try
        {
            HttpServices = new HttpServices();
            RealTimeServices = new RealTimeServices();
            FileServices = new FileServices();
            LoggersServices = FileServices.LoggersServices;
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        catch (Exception e)
        {
            LoggersServices.Log(e.TargetSite.Name, $"Unhandled exception: {e.Message}", 3);
        }
    } 

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace()
            .UseReactiveUI();
}