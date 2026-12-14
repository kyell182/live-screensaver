using System.Text.Json;
using System.Windows;
using LiveSaver.Data;
using LiveSaver.Infrastructure;
using LiveSaver.Providers.Abstractions;
using LiveSaver.Screens;
using LiveSaver.Web;
using LiveSaver.Widgets;
using Microsoft.Web.WebView2.Wpf;

namespace LiveSaver.Settings.Ui.Editor;

/// <summary>
/// Eén bewerksessie van een indeling: laadt het thema in bewerkmodus met live gegevens,
/// onthoudt wat de pagina als nieuwe indeling meldt en bewaart die bij Opslaan.
/// </summary>
public sealed class LayoutEditorSession : IDisposable
{
    private readonly SaverSettings _settings;
    private DataHub? _hub;
    private WebBridge? _bridge;

    public LayoutEditorSession(SaverSettings settings, string profile)
    {
        _settings = settings;
        Profile = profile;
        Monitor = PickMonitor(profile);
        Items = _settings.FreeLayouts.TryGetValue(profile, out var existing) ? Copy(existing.Items) : [];
    }

    public string Profile { get; }

    /// <summary>Het scherm waarvan de verhoudingen getoond worden.</summary>
    public MonitorInfo Monitor { get; }

    public List<FreeLayoutItem> Items { get; private set; }

    public async Task StartAsync(WebView2 view)
    {
        var policy = new MonitorLayoutPolicy(_settings);
        var free = policy.FreeLayoutFor(Profile);
        var layout = policy.LayoutFor(Monitor) is MonitorLayout.Black ? MonitorLayout.Full : policy.LayoutFor(Monitor);
        var placements = free is not null ? policy.FreePlacements(free) : policy.ZonePlacements(layout);

        _hub = new DataHub(new ProviderFactory(_settings).CreateFor(AllSources()), Application.Current.Dispatcher);

        var edit = new PageEdit(Profile, AvailableWidgets(), StartFromAutomatic: free is null);
        var config = PageConfig.Create(_settings, Monitor, layout, placements, edit);
        // Hetzelfde thema als op dat scherm zelf: het eigen thema uit Schermen, anders dat uit Uiterlijk.
        var theme = ThemeCatalog.Find(_settings.Monitors.ThemeFor(Monitor.DeviceName, _settings.Appearance.ThemeId))
                    ?? ThemeCatalog.Find(_settings.Appearance.ThemeId)
                    ?? throw new InvalidOperationException("Geen thema gevonden");

        _bridge = await ThemePage.LoadAsync(view, theme, _hub, config);
        _bridge.MessageReceived += OnPageMessage;
        _hub.Start();
    }

    public void Save() => _settings.FreeLayouts[Profile] = new FreeLayout { Items = Copy(Items) };

    public void Dispose()
    {
        _bridge?.Dispose();
        _hub?.Dispose();
    }

    /// <summary>De pagina stuurt { type: "layout", items: [{ id, x, y, width, height }] } na elke wijziging.</summary>
    private void OnPageMessage(JsonElement message)
    {
        if (message.GetProperty("type").GetString() != "layout") return;
        try
        {
            Items = message.GetProperty("items").Deserialize<List<FreeLayoutItem>>(JsonDefaults.Web) ?? [];
        }
        catch (JsonException ex)
        {
            AppLog.Error("Ongeldige indeling van de editor", ex);
        }
    }

    private List<EditableWidget> AvailableWidgets() =>
        WidgetCatalog.All
            .Select(d => new EditableWidget(d.Id, d.Label, d.Category, GroupOf(d.Id)))
            .ToList();

    private string? GroupOf(string id) =>
        _settings.Widgets.FirstOrDefault(w => w.Id == id)?.Group is { Length: > 0 } group ? group.Trim() : null;

    /// <summary>In de editor kan elke widget toegevoegd worden, dus alle bronnen draaien.</summary>
    private static IEnumerable<string> AllSources() =>
        WidgetCatalog.All.Select(d => d.Source).OfType<string>();

    private static MonitorInfo PickMonitor(string profile)
    {
        var monitors = MonitorEnumerator.GetAll();
        var primary = monitors.FirstOrDefault(m => m.IsPrimary) ?? monitors[0];
        return profile == LayoutProfiles.Secondary
            ? monitors.FirstOrDefault(m => !m.IsPrimary) ?? primary
            : primary;
    }

    private static List<FreeLayoutItem> Copy(IEnumerable<FreeLayoutItem> items) =>
        items.Select(i => new FreeLayoutItem { Id = i.Id, X = i.X, Y = i.Y, Width = i.Width, Height = i.Height }).ToList();
}
