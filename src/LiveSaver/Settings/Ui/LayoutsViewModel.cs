namespace LiveSaver.Settings.Ui;

/// <summary>Blok "Indeling bewerken" in het tabblad Schermen.</summary>
public sealed class LayoutsViewModel
{
    public LayoutsViewModel(SaverSettings settings, Action save) =>
        Profiles = LayoutProfiles.All.Select(p => new LayoutProfileViewModel(settings, p, save)).ToList();

    public IReadOnlyList<LayoutProfileViewModel> Profiles { get; }
}
