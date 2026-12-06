using System.Windows.Input;
using LiveSaver.Settings.Ui.Themes;
using LiveSaver.Web;

namespace LiveSaver.Settings.Ui;

/// <summary>Tab "Uiterlijk": thema, kleur, klok en teksten.</summary>
public sealed class AppearanceViewModel : ObservableObject
{
    private readonly SaverSettings _s;

    public AppearanceViewModel(SaverSettings settings)
    {
        _s = settings;
        Themes = ThemeCatalog.All();
        PickAccentCommand = new RelayCommand(p => { if (p is string color) Accent = color; });
    }

    public IReadOnlyList<ThemeInfo> Themes { get; }
    public IReadOnlyList<Choice<WindowTheme>> WindowThemes => Choices.WindowThemes;

    /// <summary>Licht/donker voor dit venster; wisselt meteen.</summary>
    public WindowTheme WindowTheme
    {
        get => _s.Appearance.WindowTheme;
        set
        {
            _s.Appearance.WindowTheme = value;
            ThemeManager.Apply(value);
            OnPropertyChanged();
        }
    }
    public IReadOnlyList<string> AccentPresets => Choices.AccentPresets;
    public ICommand PickAccentCommand { get; }

    public string ThemeId
    {
        get => _s.Appearance.ThemeId;
        set { _s.Appearance.ThemeId = value; OnPropertyChanged(); }
    }

    public string Accent
    {
        get => _s.Appearance.AccentColor;
        set { _s.Appearance.AccentColor = value.Trim(); OnPropertyChanged(); }
    }

    public bool Use24Hour
    {
        get => _s.Appearance.Use24Hour;
        set => _s.Appearance.Use24Hour = value;
    }

    public bool ShowSeconds
    {
        get => _s.Appearance.ShowSeconds;
        set => _s.Appearance.ShowSeconds = value;
    }

    public string UserName
    {
        get => _s.Appearance.UserName;
        set => _s.Appearance.UserName = value;
    }

    public string Message
    {
        get => _s.Appearance.Message;
        set => _s.Appearance.Message = value;
    }

    public bool BurnInProtection
    {
        get => _s.Behaviour.BurnInProtection;
        set => _s.Behaviour.BurnInProtection = value;
    }

    public int MouseMoveThreshold
    {
        get => _s.Behaviour.MouseMoveThreshold;
        set => _s.Behaviour.MouseMoveThreshold = Math.Clamp(value, 2, 200);
    }
}
