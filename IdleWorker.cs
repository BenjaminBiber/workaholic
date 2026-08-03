using System.Threading;

namespace Workaholic;

/// <summary>
/// Anti-Idle-Kern: bewegt regelmäßig minimal die Maus und tippt Shift, um den Windows-Idle-Timer
/// zurückzusetzen. Läuft auf einem eigenen Hintergrund-Thread und lässt sich pausieren/fortsetzen.
/// </summary>
internal sealed class IdleWorker : IDisposable
{
    // Verhältnis der Wahrscheinlichkeiten aus der Spezifikation.
    private const double ShortCycleChance = 0.15; // 15 % der Zyklen: kürzeres Intervall
    private const double MoveBackChance   = 0.60; // 60 %: Maus zurück zur Ausgangsposition

    private readonly Random _rng = new();
    private readonly Thread _thread;
    private readonly ManualResetEventSlim _resume = new(initialState: true); // gesetzt = läuft
    private readonly CancellationTokenSource _cts = new();

    public IdleWorker()
    {
        _thread = new Thread(Run) { IsBackground = true, Name = "workaholic-idle" };
    }

    /// <summary>true, solange die Ausführung pausiert ist.</summary>
    public bool IsPaused => !_resume.IsSet;

    public void Start() => _thread.Start();

    public void Pause()  => _resume.Reset();
    public void Resume() => _resume.Set();

    /// <summary>Schaltet zwischen Pause und Weiterlaufen um.</summary>
    public void TogglePause()
    {
        if (IsPaused) Resume();
        else Pause();
    }

    private void Run()
    {
        CancellationToken token = _cts.Token;

        while (!token.IsCancellationRequested)
        {
            // Warten, solange pausiert. Bricht sauber ab, wenn beendet wird.
            try { _resume.Wait(token); }
            catch (OperationCanceledException) { break; }

            DoCycle();

            // Intervall bestimmen: 15 % kurz (15-30 s), sonst normal (30-60 s).
            bool shortCycle = _rng.NextDouble() < ShortCycleChance;
            int seconds = shortCycle ? _rng.Next(15, 31) : _rng.Next(30, 61);

            // In einem Rutsch schlafen; kehrt sofort zurück, wenn Beenden angefordert wird.
            if (token.WaitHandle.WaitOne(TimeSpan.FromSeconds(seconds)))
                break;
        }
    }

    /// <summary>Ein kompletter Zyklus: Maus bewegen, Shift tippen, evtl. zurücksetzen.</summary>
    private void DoCycle()
    {
        // Ausgangsposition merken (für exaktes Zurücksetzen).
        Native.GetCursorPos(out Native.Point start);

        // 1. Maus 1-5 Pixel in zufällige Richtung bewegen.
        double angle = _rng.NextDouble() * 2 * Math.PI;
        int distance = _rng.Next(1, 6); // 1..5
        int dx = (int)Math.Round(Math.Cos(angle) * distance);
        int dy = (int)Math.Round(Math.Sin(angle) * distance);
        if (dx == 0 && dy == 0) dx = 1; // garantiert eine Bewegung

        Native.MoveMouseRelative(dx, dy);

        // 2. Shift drücken + loslassen (setzt den Idle-Timer zurück, ohne Text zu erzeugen).
        Native.TapShift();

        // 3. 60 % Chance: Maus zurück zur Ausgangsposition.
        if (_rng.NextDouble() < MoveBackChance)
            Native.SetCursorPos(start.X, start.Y);
    }

    public void Dispose()
    {
        _cts.Cancel();
        _resume.Set(); // falls pausiert: aufwecken, damit der Thread das Abbruch-Signal sieht

        if (_thread.IsAlive)
            _thread.Join(TimeSpan.FromSeconds(2));

        _cts.Dispose();
        _resume.Dispose();
    }
}
