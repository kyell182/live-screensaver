using System.Windows;
using System.Windows.Controls;

namespace LiveSaver.Settings.Ui.Controls;

/// <summary>
/// Laat een PasswordBox toch binden (WPF staat dat bewust niet toe):
/// &lt;PasswordBox ctl:PasswordBoxAssist.Password="{Binding Value, Mode=TwoWay}" /&gt;
/// </summary>
public static class PasswordBoxAssist
{
    public static readonly DependencyProperty PasswordProperty = DependencyProperty.RegisterAttached(
        "Password", typeof(string), typeof(PasswordBoxAssist),
        new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnPasswordChanged));

    private static readonly DependencyProperty IsSyncingProperty = DependencyProperty.RegisterAttached(
        "IsSyncing", typeof(bool), typeof(PasswordBoxAssist));

    public static string GetPassword(DependencyObject d) => (string)d.GetValue(PasswordProperty);

    public static void SetPassword(DependencyObject d, string value) => d.SetValue(PasswordProperty, value);

    private static void OnPasswordChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not PasswordBox box) return;

        box.PasswordChanged -= OnBoxChanged;
        if (!(bool)box.GetValue(IsSyncingProperty)) box.Password = e.NewValue as string ?? "";
        box.PasswordChanged += OnBoxChanged;
    }

    private static void OnBoxChanged(object sender, RoutedEventArgs e)
    {
        var box = (PasswordBox)sender;
        box.SetValue(IsSyncingProperty, true);
        SetPassword(box, box.Password);
        box.SetValue(IsSyncingProperty, false);
    }
}
