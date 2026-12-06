using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LiveSaver.Screens;

/// <summary>Eenvoudige tekst op zwart, voor als het thema niet kan laden of voor het miniatuurvoorbeeld.</summary>
public static class FallbackView
{
    public static UIElement Create(string text, double fontSize = 22) => new Border
    {
        Background = Brushes.Black,
        Child = new TextBlock
        {
            Text = text,
            Foreground = new SolidColorBrush(Color.FromRgb(0x00, 0xE5, 0xFF)),
            FontSize = fontSize,
            FontFamily = new FontFamily("Segoe UI"),
            TextWrapping = TextWrapping.Wrap,
            TextAlignment = TextAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(16)
        }
    };
}
