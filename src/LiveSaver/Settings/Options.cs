using LiveSaver.Input;
using LiveSaver.Screens.Care;
using LiveSaver.Widgets;

namespace LiveSaver.Settings;

/// <summary>Kleuren van het instellingenvenster (niet van de schermbeveiliging zelf).</summary>
public enum WindowTheme
{
    System,
    Light,
    Dark
}

public sealed class AppearanceOptions
{
    public WindowTheme WindowTheme { get; set; } = WindowTheme.System;
    public string ThemeId { get; set; } = "neon";
    public string AccentColor { get; set; } = "#00E5FF";
    public bool Use24Hour { get; set; } = true;
    public bool ShowSeconds { get; set; } = true;
    public string UserName { get; set; } = "";
    public string Message { get; set; } = "";

    /// <summary>Spectrum-VU-meter (regenboogbalken) op de achtergrond van elk thema, op het geluid van de pc.</summary>
    public bool AudioBackground { get; set; }
}

public sealed class WidgetSetting
{
    public string Id { get; set; } = "";
    public bool Enabled { get; set; }
    public WidgetZone Zone { get; set; }

    /// <summary>Widgets met dezelfde groepsnaam delen één plek en wisselen vanzelf (tabs). Leeg = geen groep.</summary>
    public string? Group { get; set; }
}

public sealed class BehaviourOptions
{
    /// <summary>Hoe snel een muisbeweging de schermbeveiliging stopt (een toets of klik stopt altijd).</summary>
    public WakeSensitivity WakeOnMouse { get; set; } = WakeSensitivity.Normal;

    /// <summary>Schermbescherming: verschuift de inhoud af en toe en dimt (hoeveel hangt af van het soort scherm).</summary>
    public bool BurnInProtection { get; set; } = true;

    /// <summary>Na hoeveel minuten het scherm zwart wordt: -1 = volgens het soort scherm, 0 = nooit.</summary>
    public int BlackAfterMinutes { get; set; } = PanelCare.BlackAutomatic;

    /// <summary>Eén keer per dag op GitHub kijken naar een nieuwe versie en die stil installeren.</summary>
    public bool AutoUpdate { get; set; } = true;

    /// <summary>Snel vergrendelen: een achtergrondproces houdt het live scherm klaar voor Ctrl+Alt+L.</summary>
    public bool FastLock { get; set; }
}

public sealed class WeatherOptions
{
    public string City { get; set; } = "Brugge";
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
}

public sealed class CalendarOptions
{
    /// <summary>Eén iCal-link per regel (bv. het geheime iCal-adres van Google Agenda).</summary>
    public List<string> IcsUrls { get; set; } = [];
    public int DaysAhead { get; set; } = 7;
}

public sealed class NewsOptions
{
    public string FeedUrl { get; set; } = "";
    public int MaxItems { get; set; } = 6;
}

public sealed class HostsOptions
{
    /// <summary>Regels in de vorm "Naam=host", bv. "Proxmox=192.168.1.10".</summary>
    public List<string> Hosts { get; set; } = [];
}

public sealed class ProxmoxOptions
{
    public string BaseUrl { get; set; } = "";
    public string TokenId { get; set; } = "";

    /// <summary>Versleuteld met Windows DPAPI; alleen leesbaar voor jouw Windows-account.</summary>
    public string ProtectedSecret { get; set; } = "";
    public bool IgnoreCertificateErrors { get; set; } = true;
}
