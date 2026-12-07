using LiveSaver.Infrastructure;

namespace LiveSaver.Plugins.Install;

/// <summary>Bij het opstarten, vóór er iets plugins opvraagt: oude plugins verhuizen en zips uitpakken.</summary>
public static class PluginSetup
{
    public static void Run()
    {
        LegacyPluginMigration.Run();
        PluginZipInstaller.InstallAll(AppPaths.UserWidgetsDir);
    }
}
