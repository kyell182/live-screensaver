using LiveSaver.Settings.Ui;

namespace LiveSaver.Startup;

public static class AppModeFactory
{
    public static IAppMode Create(CommandLineArgs args) => args.Mode switch
    {
        LaunchMode.Saver => new SaverMode(args.LockOnExit),
        LaunchMode.Preview => new PreviewMode(args.ParentWindow),
        LaunchMode.SelfTest => new SelfTestMode(),
        _ => new SettingsMode()
    };
}
