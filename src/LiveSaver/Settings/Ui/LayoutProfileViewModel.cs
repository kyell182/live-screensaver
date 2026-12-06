using System.Windows;
using System.Windows.Input;
using LiveSaver.Settings.Ui.Editor;

namespace LiveSaver.Settings.Ui;

/// <summary>Eén soort scherm in het blok "Indeling bewerken" (Hoofdscherm / Andere schermen).</summary>
public sealed class LayoutProfileViewModel : ObservableObject
{
    private readonly SaverSettings _settings;
    private readonly Action _save;

    public LayoutProfileViewModel(SaverSettings settings, string profile, Action save)
    {
        _settings = settings;
        _save = save;
        Profile = profile;
        EditCommand = new RelayCommand(Edit);
        ResetCommand = new RelayCommand(Reset);
    }

    public string Profile { get; }
    public string Name => LayoutProfiles.DisplayName(Profile);
    public ICommand EditCommand { get; }
    public ICommand ResetCommand { get; }

    public bool HasCustomLayout =>
        _settings.FreeLayouts.TryGetValue(Profile, out var free) && free.Items.Count > 0;

    public string State => HasCustomLayout
        ? $"Eigen indeling ({_settings.FreeLayouts[Profile].Items.Count} widgets)"
        : "Vaste hoeken (automatisch)";

    private void Edit()
    {
        var window = new LayoutEditorWindow(new LayoutEditorSession(_settings, Profile))
        {
            Owner = Application.Current.MainWindow
        };
        window.ShowDialog();
        if (window.Saved) _save();
        Refresh();
    }

    private void Reset()
    {
        _settings.FreeLayouts.Remove(Profile);
        _save();
        Refresh();
    }

    private void Refresh()
    {
        OnPropertyChanged(nameof(HasCustomLayout));
        OnPropertyChanged(nameof(State));
    }
}
