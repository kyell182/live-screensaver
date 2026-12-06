using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using LiveSaver.Data;
using LiveSaver.Infrastructure;
using LiveSaver.Web;
using Microsoft.Web.WebView2.Wpf;

namespace LiveSaver.Screens;

/// <summary>Een randloos venster dat precies één scherm bedekt en het thema toont.</summary>
public sealed class SaverWindow : Window
{
    private readonly MonitorInfo _monitor;
    private WebView2? _webView;
    private WebBridge? _bridge;

    public SaverWindow(MonitorInfo monitor)
    {
        _monitor = monitor;

        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        ShowInTaskbar = false;
        Topmost = true;
        Background = Brushes.Black;
        Cursor = Cursors.None;
        Title = $"LiveSaver {monitor.DisplayName}";

        SourceInitialized += (_, _) => PlaceOnMonitor();
        DpiChanged += (_, _) => Dispatcher.InvokeAsync(PlaceOnMonitor); // na WPF's eigen herschaling
    }

    /// <summary>Toont het thema. Bij een zwart scherm wordt dit gewoon niet opgeroepen.</summary>
    public async Task LoadThemeAsync(ThemeInfo theme, DataHub hub, PageConfig config)
    {
        try
        {
            _webView = new WebView2 { DefaultBackgroundColor = System.Drawing.Color.Black };
            Content = _webView;

            await _webView.EnsureCoreWebView2Async(await WebViewSetup.GetEnvironmentAsync());
            WebViewSetup.Configure(_webView.CoreWebView2);

            _bridge = new WebBridge(_webView.CoreWebView2, hub, config);
            _webView.CoreWebView2.Navigate(theme.StartUrl);
        }
        catch (Exception ex)
        {
            AppLog.Error("WebView2 kon niet starten (is de WebView2 Runtime geïnstalleerd?)", ex);
            Content = FallbackView.Create("WebView2 Runtime ontbreekt – installeer hem via go.microsoft.com/fwlink/p/?LinkId=2124703");
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _bridge?.Dispose();
        _webView?.Dispose();
        base.OnClosed(e);
    }

    private void PlaceOnMonitor() => WindowPlacer.Cover(this, _monitor.Bounds, activate: _monitor.IsPrimary);
}
