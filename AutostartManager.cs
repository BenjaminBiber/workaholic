using Microsoft.Win32;

namespace Workaholic;

/// <summary>
/// Verwaltet den Autostart-Eintrag unter
/// <c>HKCU\Software\Microsoft\Windows\CurrentVersion\Run</c> (kein Adminrecht nötig).
/// </summary>
internal static class AutostartManager
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName  = "workaholic";

    private static string ExecutablePath =>
        Environment.ProcessPath
        ?? throw new InvalidOperationException("Pfad der laufenden Anwendung nicht ermittelbar.");

    /// <summary>true, wenn der Autostart-Eintrag auf genau diese Exe zeigt.</summary>
    public static bool IsEnabled()
    {
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
        return key?.GetValue(ValueName) is string stored
               && string.Equals(stored.Trim('"'), ExecutablePath, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Schaltet den Autostart um und liefert den neuen Zustand zurück.</summary>
    public static bool Toggle()
    {
        if (IsEnabled())
        {
            Disable();
            return false;
        }

        Enable();
        return true;
    }

    private static void Enable()
    {
        using RegistryKey key = Registry.CurrentUser.CreateSubKey(RunKeyPath, writable: true);
        key.SetValue(ValueName, $"\"{ExecutablePath}\""); // Pfad quoten (Leerzeichen)
    }

    private static void Disable()
    {
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true);
        key?.DeleteValue(ValueName, throwOnMissingValue: false);
    }
}
