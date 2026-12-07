using System.Windows;
using System.Windows.Threading;
using LiveSaver.Infrastructure;
using LiveSaver.Plugins.Install;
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
        PluginSetup.Run();
        var args = CommandLineArgs.Parse(e.Args);
        AppLog.Info($"Start in modus {args.Mode} ({string.Join(' ', e.Args)})");

        try
        {
            _mode = AppModeFactory.Create(args);
            _mode.Start();
        }
        catch (Exception ex)
        {
            Fail(ex);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _mode?.Dispose();
        base.OnExit(e);
    }

    private static void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        e.Handled = true;
        AppLog.Error("Onverwachte fout", e.Exception);

        // Geen enkel venster meer open: niet onzichtbaar blijven draaien, maar melden en stoppen.
        if (Current.Windows.Count == 0) Fail(e.Exception);
    }

    /// <summary>Opstarten mislukt: duidelijke melding (met waar het logbestand staat) en afsluiten.</summary>
    private static void Fail(Exception ex)
    {
        AppLog.Error("Opstarten mislukt", ex);
        if (Current is App { _mode: not SelfTestMode })
        {
            MessageBox.Show(
                $"LiveSaver kon niet starten:\n\n{ex.Message}\n\nMeer details in {AppPaths.LogFile}",
                "LiveSaver", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        Current.Shutdown(1);
    }
}
