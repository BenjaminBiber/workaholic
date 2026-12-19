<p align="center">
  <img src="Assets/workaholic.ico" alt="workaholic" width="96">
</p>

# workaholic

Eine kleine Windows-Tray-App (C# / Windows Forms, `net10.0-windows`), die den Windows-Idle-Timer
zurücksetzt. Dazu bewegt sie in zufälligen Abständen die Maus minimal und tippt die Shift-Taste.
Die App hat kein Fenster und lebt ausschließlich im Infobereich der Taskleiste.

> workaholic erzeugt echte Eingabe-Events per `SendInput`. Solange die App aktiv ist, gilt der
> Rechner für Windows und alle Programme, die den Idle-Zustand auswerten, nicht als untätig.
> Mit **Pause** lässt sich das jederzeit abschalten.

## Funktionen

- **Idle-Timer zurücksetzen**: pro Zyklus wird die Maus um 1–5 Pixel in eine zufällige Richtung
  bewegt und anschließend Shift gedrückt und losgelassen (erzeugt keinen Text).
- **Zufällige Intervalle**: nach jedem Zyklus wartet die App 30–60 Sekunden, in etwa 15 % der Fälle
  nur 15–30 Sekunden.
- **Cursor-Rücksprung**: mit 60 % Wahrscheinlichkeit wird der Mauszeiger danach exakt auf die
  Ausgangsposition zurückgesetzt.
- **Pause / Fortsetzen** per Linksklick auf das Tray-Icon oder über das Menü; ein farbiges Icon
  bedeutet aktiv, ein ausgegrautes Icon bedeutet pausiert.
- **Autostart mit Windows** (umschaltbar, `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`,
  kein Adminrecht nötig).
- **Single-Instance**: ein zweiter Start (z. B. Autostart plus manuell) beendet sich sofort.

## Installation

1. Die aktuelle `workaholic-vX.Y.Z.exe` von der Seite
   [Releases](https://github.com/BenjaminBiber/workaholic/releases) herunterladen.
2. Die Datei an einen festen Ort legen und starten. Die Exe ist self-contained (win-x64), eine
   installierte .NET-Laufzeit ist nicht nötig.

Wird der Autostart aktiviert, zeigt der Registry-Eintrag auf den Pfad der laufenden Exe. Beim
Verschieben der Datei den Autostart daher neu setzen.

## Bedienung

Nach dem Start erscheint das Icon im Infobereich; die App ist sofort aktiv.

| Aktion | Wirkung |
|---|---|
| Linksklick auf das Icon | zwischen aktiv und pausiert umschalten |
| Rechtsklick auf das Icon | Kontextmenü öffnen |

Menüeinträge:

- **workaholic — aktiv / pausiert**: Statusanzeige (nicht anklickbar)
- **Pause / Fortsetzen**: Zyklen anhalten bzw. wieder aufnehmen
- **Mit Windows starten**: Autostart ein- oder ausschalten (Haken = aktiv); schlägt das Ändern
  fehl, erscheint eine Warnung als Sprechblase
- **Beenden**: App schließen und Icon entfernen

Einstellungen werden nicht gespeichert; die Intervalle und Wahrscheinlichkeiten sind im Code
festgelegt (`IdleWorker.cs`).

## Selbst bauen

Voraussetzung: Windows und das .NET-10-SDK.

```bash
dotnet build workaholic.csproj
dotnet publish workaholic.csproj -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -o publish
```

Das Ergebnis ist `publish/workaholic.exe`.

## Releases

Der Workflow [Release](.github/workflows/release.yml) wird manuell über *Run workflow* gestartet
und fragt, ob `patch`, `minor` oder `major` angehoben werden soll. Er ermittelt die nächste
Version aus dem letzten Tag `vX.Y.Z`, veröffentlicht die Exe wie oben (self-contained
Single-File, win-x64) und legt ein GitHub-Release mit Tag und `workaholic-vX.Y.Z.exe` an.

## Lizenz

MIT – siehe [LICENSE](LICENSE).
