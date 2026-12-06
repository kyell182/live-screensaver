using System.Windows;
using System.Windows.Threading;
using LiveSaver.Infrastructure;
using LiveSaver.Startup;
using LiveSaver.Updates;

namespace LiveSaver;

public partial class App : Application
{
    private IAppMode? _mode;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnUnhandledException;

        UpdateCleanup.Run();
        var args = CommandLineArgs.Parse(e.Args);
        AppLog.Info($"Start in modus {args.Mode} ({string.Join(' ', e.Args)})");

        _mode = AppModeFactory.Create(args);
        _mode.Start();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _mode?.Dispose();
        base.OnExit(e);
    }

    private static void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        AppLog.Error("Onverwachte fout", e.Exception);
        e.Handled = true;
    }
}
