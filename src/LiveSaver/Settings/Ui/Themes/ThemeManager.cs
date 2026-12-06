using System.Windows;
using Microsoft.Win32;

namespace LiveSaver.Settings.Ui.Themes;

/// <summary>Wisselt het instellingenvenster live tussen licht en donker, of volgt Windows.</summary>
public static class ThemeManager
{
    private const string PersonalizeKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
    private static WindowTheme _choice = WindowTheme.System;
    private static bool _listening;

    public static bool IsDark { get; private set; } = true;

    public static void Apply(WindowTheme choice)
    {
        _choice = choice;
        IsDark = choice switch
        {
            WindowTheme.Light => false,
            WindowTheme.Dark => true,
            _ => !WindowsUsesLightApps()
        };

        SwapPalette(IsDark ? "Dark" : "Light");
        foreach (Window window in Application.Current.Windows) TitleBar.Apply(window, IsDark);
        ListenForSystemChanges();
    }

    private static void SwapPalette(string name)
    {
        var palette = new ResourceDictionary
        {
            Source = new Uri($"/LiveSaver;component/Settings/Ui/Themes/{name}.xaml", UriKind.Relative)
        };
        var dictionaries = Application.Current.Resources.MergedDictionaries;
        if (dictionaries.Count > 0) dictionaries[0] = palette;
        else dictionaries.Insert(0, palette);
    }

    private static bool WindowsUsesLightApps()
    {
        using var key = Registry.CurrentUser.OpenSubKey(PersonalizeKey);
        return key?.GetValue("AppsUseLightTheme") is int value && value == 1;
    }

    /// <summary>Bij "Systeem": meewisselen als je in Windows van licht naar donker gaat.</summary>
    private static void ListenForSystemChanges()
    {
        if (_listening) return;
        _listening = true;
        SystemEvents.UserPreferenceChanged += (_, e) =>
        {
            if (e.Category == UserPreferenceCategory.General && _choice == WindowTheme.System)
                Application.Current.Dispatcher.InvokeAsync(() => Apply(WindowTheme.System));
        };
    }
}
