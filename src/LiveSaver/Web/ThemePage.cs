using LiveSaver.Data;
using LiveSaver.Infrastructure;
using Microsoft.Web.WebView2.Wpf;

namespace LiveSaver.Web;

/// <summary>Laadt een thema in een WebView2 en koppelt het aan de gegevens (schermbeveiliging én editor).</summary>
public static class ThemePage
{
    public static async Task<WebBridge> LoadAsync(WebView2 view, ThemeInfo theme, DataHub hub, PageConfig config)
    {
        view.DefaultBackgroundColor = System.Drawing.Color.Black;
        await view.EnsureCoreWebView2Async(await WebViewSetup.GetEnvironmentAsync());
        WebViewSetup.Configure(view.CoreWebView2);

        var bridge = new WebBridge(view.CoreWebView2, hub, config);
        view.CoreWebView2.NavigationCompleted += LogLoadTime;
        view.CoreWebView2.Navigate(theme.StartUrl);
        return bridge;
    }

    private static void LogLoadTime(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs e)
    {
        if (sender is Microsoft.Web.WebView2.Core.CoreWebView2 core) core.NavigationCompleted -= LogLoadTime;
        AppLog.Info($"Thema geladen na {StartupClock.ElapsedMs} ms");
    }
}
