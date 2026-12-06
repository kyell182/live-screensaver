using System.ComponentModel;
using System.Windows;

namespace LiveSaver.Settings.Ui;

public partial class SettingsWindow : Window
{
    private readonly SettingsViewModel _viewModel;

    public SettingsWindow(SettingsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;

        // PasswordBox kan (bewust) niet binden; daarom hier met de hand.
        ProxmoxSecretBox.Password = viewModel.Sources.ProxmoxSecret;
        ProxmoxSecretBox.PasswordChanged += (_, _) => viewModel.Sources.ProxmoxSecret = ProxmoxSecretBox.Password;
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        _viewModel.Save(); // niets kwijtspelen bij sluiten
        base.OnClosing(e);
    }
}
