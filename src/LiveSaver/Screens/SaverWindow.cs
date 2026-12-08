using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using LiveSaver.Data;
using LiveSaver.Infrastructure;
using LiveSaver.Web;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;

namespace LiveSaver.Screens;

/// <summary>Een randloos venster dat precies één scherm bedekt en het thema toont.</summary>
public sealed class SaverWindow : Window
{
    private readonly MonitorInfo _monitor;
    private WebView2? _webView;
    private WebBridge? _bridge;
    private bool _parked;

    /// <param name="blockScreensaver">Bij live vergrendelen: de schermbeveiliging van Windows tegenhouden.</param>
    /// <param name="parked">Buiten beeld klaarzetten (snel vergrendelen); <see cref="Present"/> toont het venster.</param>
    public SaverWindow(MonitorInfo monitor, bool blockScreensaver = false, bool parked = false)
    {
        _monitor = monitor;
        _parked = parked;
        if (blockScreensaver) ScreensaverBlocker.Attach(this);
        if (parked)
        {
            ShowActivated = false;
            HiddenFromAltTab.Apply(this);
        }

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
            _webView = new WebView2();
            Content = _webView;
            _bridge = await ThemePage.LoadAsync(_webView, theme, hub, config);
            if (_parked) _webView.Visibility = Visibility.Hidden; // niet tekenen zolang het buiten beeld staat
        }
        catch (WebView2RuntimeNotFoundException ex)
        {
            AppLog.Error("WebView2 Runtime ontbreekt", ex);
            Content = FallbackView.Create("WebView2 Runtime ontbreekt – installeer hem via go.microsoft.com/fwlink/p/?LinkId=2124703");
        }
        catch (Exception ex)
        {
            AppLog.Error("Webweergave kon niet starten", ex);
            Content = FallbackView.Create($"Webweergave kon niet starten ({ex.GetType().Name}) – meer in het logbestand");
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _bridge?.Dispose();
        _webView?.Dispose();
        base.OnClosed(e);
    }

    /// <summary>Klaargezet venster meteen tonen over zijn scherm.</summary>
    public void Present()
    {
        _parked = false;
        if (_webView is not null) _webView.Visibility = Visibility.Visible;
        PlaceOnMonitor();
        if (_monitor.IsPrimary) Activate();
    }

    /// <summary>Terug buiten beeld zetten en niet meer tekenen, klaar voor de volgende keer.</summary>
    public void Park()
    {
        _parked = true;
        if (_webView is not null) _webView.Visibility = Visibility.Hidden;
        PlaceOnMonitor();
    }

    private void PlaceOnMonitor()
    {
        if (_parked) WindowPlacer.Park(this, _monitor.Bounds);
        else WindowPlacer.Cover(this, _monitor.Bounds, activate: _monitor.IsPrimary);
    }
}
