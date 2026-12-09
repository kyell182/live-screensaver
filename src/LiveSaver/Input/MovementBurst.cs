namespace LiveSaver.Input;

/// <summary>
/// Telt de afstand die de muis aflegt binnen één aaneengesloten beweging. Staat de muis even stil
/// (<see cref="Pause"/>), dan begint de telling opnieuw. Zo stopt een tik tegen de muis of een trillend
/// bureau de schermbeveiliging niet (ook niet na vele kleine schokjes), een echte beweging wel.
/// </summary>
public sealed class MovementBurst
{
    public static readonly TimeSpan Pause = TimeSpan.FromMilliseconds(250);

    private readonly double _distance;
    private (int X, int Y)? _last;
    private uint _lastTime;
    private double _travelled;

    /// <param name="distance">Af te leggen afstand in fysieke pixels.</param>
    public MovementBurst(double distance) => _distance = distance;

    /// <summary>Nieuwe muispositie (met de tijd van Windows in ms); true = genoeg bewogen.</summary>
    public bool Add(int x, int y, uint timeMs)
    {
        if (_last is { } last && unchecked(timeMs - _lastTime) <= Pause.TotalMilliseconds)
        {
            var dx = x - last.X;
            var dy = y - last.Y;
            _travelled += Math.Sqrt(dx * dx + dy * dy);
        }
        else
        {
            _travelled = 0; // nieuwe beweging
        }

        _last = (x, y);
        _lastTime = timeMs;
        return _travelled >= _distance;
    }
}
