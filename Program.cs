using System.Windows.Forms;

namespace Workaholic;

internal static class Program
{
    // Eindeutiger Name für die Single-Instance-Sperre (pro Benutzer-Sitzung).
    private const string MutexName = "Workaholic.SingleInstance.7C1E4B92";

    [STAThread]
    private static void Main()
    {
        // Single-Instance: ein zweiter Start (z. B. Autostart + manuell) beendet sich sofort.
        using var mutex = new Mutex(initiallyOwned: true, MutexName, out bool createdNew);
        if (!createdNew)
            return;

        ApplicationConfiguration.Initialize();
        using var context = new TrayContext();
        Application.Run(context);

        // mutex wird durch 'using' erst hier freigegeben – hält die Sperre die ganze Laufzeit.
        GC.KeepAlive(mutex);
    }
}
