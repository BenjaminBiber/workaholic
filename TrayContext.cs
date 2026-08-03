using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace Workaholic;

/// <summary>
/// Verbindet das Tray-Icon samt Kontextmenü mit dem <see cref="IdleWorker"/>.
/// Kein sichtbares Fenster – die App lebt ausschließlich im Infobereich.
/// Farbiges Icon = aktiv, ausgegrautes Icon = pausiert.
/// </summary>
internal sealed class TrayContext : ApplicationContext
{
    private readonly IdleWorker _worker = new();
    private readonly NotifyIcon _notifyIcon;
    private readonly ContextMenuStrip _menu;
    private readonly ToolStripMenuItem _statusItem;
    private readonly ToolStripMenuItem _pauseItem;
    private readonly ToolStripMenuItem _autostartItem;
    private readonly Icon _iconActive;
    private readonly Icon _iconPaused;

    public TrayContext()
    {
        _iconActive = LoadIcon("workaholic.ico", SystemIcons.Application);
        _iconPaused = LoadIcon("workaholic-paused.ico", _iconActive);

        _statusItem = new ToolStripMenuItem("workaholic — aktiv") { Enabled = false };
        _pauseItem  = new ToolStripMenuItem("Pause", image: null, (_, _) => TogglePause());
        _autostartItem = new ToolStripMenuItem("Mit Windows starten", image: null, (_, _) => ToggleAutostart())
        {
            Checked = SafeIsAutostartEnabled(),
        };

        _menu = new ContextMenuStrip();
        _menu.Items.Add(_statusItem);
        _menu.Items.Add(new ToolStripSeparator());
        _menu.Items.Add(_pauseItem);
        _menu.Items.Add(_autostartItem);
        _menu.Items.Add(new ToolStripSeparator());
        _menu.Items.Add(new ToolStripMenuItem("Beenden", image: null, (_, _) => ExitApp()));

        _notifyIcon = new NotifyIcon
        {
            Icon = _iconActive,
            Text = "workaholic — aktiv",
            Visible = true,
            ContextMenuStrip = _menu,
        };
        // Linksklick aufs Icon schaltet zwischen aktiv und pausiert um.
        // (Rechtsklick öffnet weiterhin automatisch das Kontextmenü.)
        _notifyIcon.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
                TogglePause();
        };

        _worker.Start();
    }

    private void TogglePause()
    {
        _worker.TogglePause();
        ApplyState();
    }

    /// <summary>Spiegelt den aktuellen Zustand in Icon, Tooltip und Menü.</summary>
    private void ApplyState()
    {
        bool paused = _worker.IsPaused;
        _notifyIcon.Icon = paused ? _iconPaused : _iconActive;
        _pauseItem.Text  = paused ? "Fortsetzen" : "Pause";
        string status = paused ? "pausiert" : "aktiv";
        _statusItem.Text = $"workaholic — {status}";
        // NotifyIcon.Text ist auf 63 Zeichen begrenzt – hier unkritisch.
        _notifyIcon.Text = $"workaholic — {status}";
    }

    private void ToggleAutostart()
    {
        try
        {
            _autostartItem.Checked = AutostartManager.Toggle();
        }
        catch (Exception ex)
        {
            _notifyIcon.ShowBalloonTip(3000, "workaholic",
                $"Autostart konnte nicht geändert werden: {ex.Message}", ToolTipIcon.Warning);
        }
    }

    private void ExitApp()
    {
        _notifyIcon.Visible = false; // Icon sofort entfernen (kein „Geister-Icon")
        ExitThread();                // beendet die Application.Run-Schleife → Dispose folgt
    }

    private static bool SafeIsAutostartEnabled()
    {
        try { return AutostartManager.IsEnabled(); }
        catch { return false; }
    }

    /// <summary>
    /// Lädt eine eingebettete .ico in Tray-Größe. Findet die Ressource nicht statt,
    /// wird das übergebene Ersatz-Icon zurückgegeben.
    /// </summary>
    private static Icon LoadIcon(string fileName, Icon fallback)
    {
        try
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            string? name = asm.GetManifestResourceNames()
                .FirstOrDefault(n => n.EndsWith("." + fileName, StringComparison.OrdinalIgnoreCase));

            if (name is not null)
            {
                using Stream? stream = asm.GetManifestResourceStream(name);
                if (stream is not null)
                    return new Icon(stream, SystemInformation.SmallIconSize);
            }
        }
        catch
        {
            // fällt auf das Ersatz-Icon zurück
        }

        return fallback;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _worker.Dispose();
            _notifyIcon.Dispose();
            _menu.Dispose();
            // _iconActive/_iconPaused: Handles werden beim Prozessende freigegeben;
            // kein explizites Dispose, um das gemeinsame SystemIcons-Fallback nicht zu treffen.
        }

        base.Dispose(disposing);
    }
}
