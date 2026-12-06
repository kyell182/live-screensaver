namespace LiveSaver.Startup;

/// <summary>Eén manier waarop de app kan draaien (schermbeveiliging, voorbeeld of instellingen).</summary>
public interface IAppMode : IDisposable
{
    void Start();
}
