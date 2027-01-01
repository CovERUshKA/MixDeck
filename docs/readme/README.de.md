[English](../../README.md) · [Русский](README.ru.md) · **Deutsch** · [Español](README.es.md) · [Français](README.fr.md) · [Português (BR)](README.pt-BR.md) · [Українська](README.uk.md) · [简体中文](README.zh-CN.md) · [日本語](README.ja.md) · [한국어](README.ko.md)

# MixDeck

Spielen Sie Musik und kurze Sounds direkt über Ihr gewohntes Mikrofon ab. Der Windows-Audioeffekt MixDeckMic mischt den Titel mit Ihrer Stimme. Im Spiel oder Sprachchat bleibt dasselbe Mikrofon ausgewählt. Die Lautstärke für Ihre Kopfhörer und für den Chat regeln Sie getrennt.

![Bibliothek und Mixer in der englischen Oberfläche](../images/mixdeck.png)

**Design.** Oben in der App und auf der Website lässt sich das Design wählen. Der Monitor übernimmt die Systemeinstellung, die Sonne steht für hell und der Mond für dunkel. Apps und Browser speichern die Auswahl getrennt.

## Download für Windows 10 und 11 x64

Wählen Sie eine Datei. Alle drei Varianten enthalten das Mikrofonmodul.

- **[MixDeck-Setup.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck-Setup.exe)** — Empfohlenes Installationsprogramm mit .NET.
- [MixDeck-Standalone.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck-Standalone.exe) — Portable Version mit .NET.
- [MixDeck.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck.exe) — Kleinere portable Version. Erfordert die [.NET 10 Desktop Runtime x64](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).

Wählen Sie im Assistenten einen Ordner für `MixDeck.exe`. Eine Verknüpfung wird im Startmenü angelegt, auf Wunsch auch auf dem Desktop.

Für ein Update der MSI-Version laden Sie `MixDeck-Setup.msi` manuell von [GitHub Releases](https://github.com/CovERUshKA/MixDeck/releases/latest) herunter. Schließen Sie MixDeck und starten Sie die Datei. Vor dem Wechsel zu `MixDeck-Setup.exe` deinstallieren Sie bitte die MSI-Version.

Bei einer portablen Version behalten Sie die EXE, damit Sie das Mikrofonmodul bei Bedarf trennen können.

## Mikrofon einrichten und testen

1. Starten Sie MixDeck. Beim ersten Start ist Englisch eingestellt. Wählen Sie oben **English → Deutsch**.
2. Beenden Sie laufende Anrufe und Aufnahmen. Wählen Sie Ihr Mikrofon und klicken Sie auf **Mikrofon verbinden → Verbinden**.
3. Windows fragt nach Administratorrechten. Das Modul ist unsigniert. Bestätigen Sie die Abfrage nur für eine vertrauenswürdige Datei. Beim Neustart des Windows-Audiodienstes fällt der Ton kurz aus.
4. Wählen Sie **Signal prüfen → Prüfen**. Andere Programme mit Zugriff auf das Mikrofon können den etwa zwei Sekunden langen Testton empfangen. MixDeck speichert keine Aufnahme.
5. Sobald MixDeck das Signal erkennt, wählen Sie im Spiel oder Chat genau dieses Mikrofon.

## Musik und Hotkeys

Ziehen Sie Audiodateien ins Fenster oder klicken Sie auf **Hinzufügen**. MixDeck unterstützt MP3, WAV, FLAC, M4A, AAC und WMA, sofern Windows die Datei decodieren kann. Aktivieren Sie **Ans Mikrofon** und starten Sie den Titel mit ▶. Für den Einstieg eignen sich 20 % bei **Musik im Mikrofon** und 100 % bei **Stimme bei Musik**.

Mit den Pfeiltasten neben der Wiedergabetaste wechseln Sie den Titel. Beim Start eines neuen Titels endet der vorherige. Zum Vorhören schalten Sie **Ans Mikrofon** aus und wählen unter **Lokale Wiedergabe** Ihre Kopfhörer. Die Stimme kehrt bei einer Pause oder einem Stopp zur normalen Lautstärke zurück.

![Hotkey für einen Titel in der englischen Oberfläche zuweisen](../images/hotkeys.png)

Klicken Sie in der Titelzeile auf das Tastatursymbol mit **Zuweisen** oder dem bisherigen Hotkey. Drücken Sie die gewünschten Tasten und wählen Sie **Speichern**. Mit **Neu zuweisen** übertragen Sie einen belegten Hotkey von einem anderen Titel. **Entfernen** löscht die Zuweisung.

- **Ctrl+Alt+1** bis **Ctrl+Alt+9** sind die Vorgaben für die ersten neun Titel. Auch allen weiteren Titeln können Sie Hotkeys geben.
- Der Hotkey startet den Titel von vorn, auch wenn MixDeck minimiert ist. **Ctrl+Alt+0** stoppt die Wiedergabe bei aktivierten globalen Hotkeys. Auf deutschen Tastaturen entspricht **Ctrl** der Taste **Strg**.

## Wie nutze ich mein Smartphone als Mikrofon mit VoxLane?

Wählen Sie in [VoxLane](https://coverushka.github.io/VoxLane/), in MixDeck ab Version 1.3.0 und im Chat dasselbe Mikrofon mit dem MixDeckMic-Effekt (APO). Aktivieren Sie in MixDeck „Ans Mikrofon“ und „Auto-Ducking“. MixDeck erkennt anhand des von VoxLane verarbeiteten Sprachsignals, wann es die Musik absenken soll.

[SharedMic SDK](https://github.com/CovERUshKA/VoxLane/tree/main/SDK)

## Kompatibilität und Entfernung

Getestet mit **WO Mic Device unter Windows 11 x64**. Andere Mikrofone hängen vom Treiber und den verfügbaren Audioeffekten ab. Exklusiver Zugriff kann den Effekt umgehen. Bei Aussetzern prüfen Sie die Rauschunterdrückung im Chat. Lassen Sie die Windows-Schutzfunktionen aktiviert.

Lassen Sie den Effekt verbunden, wenn VoxLane oder eine andere App ihn noch nutzt. Wenn Sie den Effekt nicht mehr benötigen, wählen Sie **Mikrofon → ⚙ → Trennen**. Bestätigen Sie die Windows-Abfrage und warten Sie, bis der Ton zurückkehrt. Deinstallieren Sie MixDeck über die Windows-Einstellungen oder löschen Sie die portable EXE.

## Neu in Version 1.2.0

- **Mikrofon → Diagnose** prüft die Einstellungen ohne Aufnahme oder Testton. Ob der Ton am Eingang ankommt, testen Sie separat mit **Signal prüfen**.
- Klicken Sie unter **Mixer** auf **Auto-Ducking** und legen Sie die Sprachschwelle und die Absenkung in Prozent fest. Aktivieren Sie die Funktion mit dem Schalter rechts. Wenn Sie sprechen, wird die Musik für Ihre Gesprächspartner leiser. Der Kopfhörerpegel bleibt gleich.
- Verwenden Sie noch das Modul aus Version 1.1, wählen Sie außerhalb eines Anrufs **Modul aktualisieren**. Dafür sind Administratorrechte erforderlich. Windows startet den Audiodienst kurz neu.
- **Nach Updates suchen** oben im Fenster startet eine manuelle Suche und öffnet **Updates**. Dort können Sie **Automatische Suche** ausschalten. Standardmäßig prüft MixDeck GitHub Releases bei jedem Start und alle 6 Stunden.
- Die neue Installation und beide portablen Versionen lassen sich direkt in der App aktualisieren. Der Installationsordner bleibt erhalten. Bei einer neuen Version erscheint oben rechts anstelle der Schaltfläche die farbig hervorgehobene Versionsnummer **vX.Y.Z**. Klicken Sie darauf und wählen Sie **Herunterladen → Installieren und neu starten**. Download und Installation starten jeweils erst auf Ihren Klick.

[Wiki](../../wiki/Home.md) · [Fehlersuche](../../wiki/Troubleshooting.md) · [Alle Versionen](https://github.com/CovERUshKA/MixDeck/releases)
