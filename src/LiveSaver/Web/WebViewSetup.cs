using LiveSaver.Infrastructure;
using LiveSaver.Plugins;
using Microsoft.Web.WebView2.Core;

namespace LiveSaver.Web;

/// <summary>Eén gedeelde WebView2-omgeving en de vaste instellingen voor elke schermbeveiligingspagina.</summary>
public static class WebViewSetup
{
    private static Task<CoreWebView2Environment>? _environment;

    public static Task<CoreWebView2Environment> GetEnvironmentAsync() =>
        _environment ??= CoreWebView2Environment.CreateAsync(null, AppPaths.WebViewDataDir);

    public static void Configure(CoreWebView2 core)
    {
        var settings = core.Settings;
        settings.AreDefaultContextMenusEnabled = false;
        settings.AreDevToolsEnabled = false;
        settings.IsStatusBarEnabled = false;
        settings.IsZoomControlEnabled = false;
        settings.AreBrowserAcceleratorKeysEnabled = false;
        settings.IsPinchZoomEnabled = false;

        core.SetVirtualHostNameToFolderMapping(
            ThemeCatalog.BuiltInHost, AppPaths.BuiltInThemesDir, CoreWebView2HostResourceAccessKind.Allow);
        core.SetVirtualHostNameToFolderMapping(
            ThemeCatalog.UserHost, AppPaths.UserThemesDir, CoreWebView2HostResourceAccessKind.Allow);
        core.SetVirtualHostNameToFolderMapping(
            PluginCatalog.UserHost, AppPaths.UserWidgetsDir, CoreWebView2HostResourceAccessKind.Allow);

        if (Directory.Exists(AppPaths.BuiltInWidgetsDir))
            core.SetVirtualHostNameToFolderMapping(
                PluginCatalog.BuiltInHost, AppPaths.BuiltInWidgetsDir, CoreWebView2HostResourceAccessKind.Allow);
    }
}
