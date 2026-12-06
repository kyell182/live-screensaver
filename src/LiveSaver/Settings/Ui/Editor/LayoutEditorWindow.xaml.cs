using System.Windows;
using LiveSaver.Infrastructure;
using LiveSaver.Settings.Ui.Themes;

namespace LiveSaver.Settings.Ui.Editor;

/// <summary>Venster rond de editor: houdt het voorbeeld op schermverhouding en regelt Opslaan/Annuleren.</summary>
public partial class LayoutEditorWindow : Window
{
    private readonly LayoutEditorSession _session;

    public LayoutEditorWindow(LayoutEditorSession session)
    {
        InitializeComponent();
        TitleBar.Apply(this, ThemeManager.IsDark);
        _session = session;

        var name = LayoutProfiles.DisplayName(session.Profile);
        Title = $"Indeling bewerken – {name}";
        Heading.Text = $"Indeling: {name}";
        SubHeading.Text = $"Voorbeeld op de verhoudingen van {session.Monitor.DisplayName}, met live gegevens.";

        Host.SizeChanged += (_, _) => FitPreview();
        Loaded += async (_, _) => await StartAsync();
    }

    public bool Saved { get; private set; }

    private async Task StartAsync()
    {
        try
        {
            await _session.StartAsync(View);
            FitPreview();
        }
        catch (Exception ex)
        {
            AppLog.Error("Editor kon niet starten", ex);
            MessageBox.Show(this, $"De editor kon niet starten: {ex.Message}", "LiveSaver",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            Close();
        }
    }

    /// <summary>Zelfde verhouding als het echte scherm, en zoom zodat de pagina even breed "denkt" te zijn.</summary>
    private void FitPreview()
    {
        var monitor = _session.Monitor;
        var available = new Size(Math.Max(1, Host.ActualWidth - 16), Math.Max(1, Host.ActualHeight - 16));
        var aspect = (double)monitor.Bounds.Width / monitor.Bounds.Height;

        var width = Math.Min(available.Width, available.Height * aspect);
        View.Width = width;
        View.Height = width / aspect;
        if (monitor.LogicalWidth > 0) View.ZoomFactor = width / monitor.LogicalWidth;
    }

    private void OnSave(object sender, RoutedEventArgs e)
    {
        _session.Save();
        Saved = true;
        Close();
    }

    private void OnCancel(object sender, RoutedEventArgs e) => Close();

    protected override void OnClosed(EventArgs e)
    {
        _session.Dispose();
        View.Dispose();
        base.OnClosed(e);
    }
}
