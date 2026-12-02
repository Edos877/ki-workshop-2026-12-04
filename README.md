# KI-Workshop · Übungsrepo

Übungsprojekt für den Workshop **„Generative KI in der Softwareentwicklung“**
von [KI-Fit](https://ki-fit.com). Ein kleiner, fiktiver Bestellservice eines
Onlineshops: kein Produktivcode, keine echten Daten, keine Zugangsdaten.

## Einrichtung (bitte vor dem Workshop testen, etwa 10 Minuten)

Benötigt:
- Git
- **.NET SDK**, Version 8 oder neuer (getestet mit 8, 10 und 11)
- **Node.js 22 oder neuer**, nur für die optionale TypeScript-Variante
- Visual Studio, VS Code oder Rider
- Claude Code und/oder GitHub Copilot mit Ihrer Lizenz

### Schritt 1: Prüfen, was schon installiert ist

Öffnen Sie ein Terminal (Windows: „Terminal“ oder „PowerShell“, Mac: „Terminal“)
und geben Sie ein:

```bash
git --version
dotnet --list-sdks
node -v
```

- `dotnet --list-sdks` zeigt eine Zeile, die mit 8, 9, 10 oder 11 beginnt: .NET ist bereit.
- `node -v` zeigt v22 oder höher: Node.js ist bereit.
- Meldet das Terminal „command not found“ oder „wird nicht erkannt“ oder bleibt
  die Ausgabe leer, fehlt das Programm. Dann weiter mit Schritt 2, sonst direkt zu Schritt 3.

### Schritt 2: Fehlendes installieren

| | Windows (im Terminal eingeben) | Mac |
|---|---|---|
| Git | `winget install Git.Git` | Beim ersten `git --version` bietet macOS an, die Entwicklerwerkzeuge zu installieren: auf „Installieren“ klicken |
| .NET SDK | `winget install Microsoft.DotNet.SDK.10` | Installer von [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/10.0) (Mac mit Apple-Chip: „Arm64“) oder `brew install --cask dotnet-sdk` |
| Node.js (optional) | `winget install OpenJS.NodeJS.LTS` | Installer „LTS“ von [nodejs.org](https://nodejs.org) |

**Danach das Terminal schließen und neu öffnen.** Erst dann findet es die neu
installierten Programme.

Visual Studio 2022 oder neuer bringt .NET bereits mit. Auf Firmenrechnern ohne
Adminrechte fragen Sie bitte vorab Ihre IT. Linux: siehe
[Anleitung von Microsoft](https://learn.microsoft.com/dotnet/core/install/linux).

**Einrichtung mit einem KI-Agenten (Claude Code, Copilot und andere):** Lassen
Sie den Agenten gerne prüfen und testen. Fehlende Programme installieren Sie
aber bitte selbst wie oben beschrieben. Agenten weichen sonst gern auf eine
vorübergehende Installation in einem Temp-Ordner aus: Der Test ist dann grün,
im Workshop fehlt das Programm aber wieder.

### Schritt 3: Repo klonen und testen

```bash
git clone https://github.com/Edos877/ki-workshop-2026-12-04.git
cd ki-workshop-2026-12-04

dotnet test            # erwartet: 18 Tests bestanden

cd ts
npm ci                 # installiert genau die Versionen aus package-lock.json
npm test               # erwartet: 11 Tests bestanden
```

Beim allerersten `dotnet test` zeigt .NET einen Begrüßungstext und einen Hinweis
zu einem HTTPS-Zertifikat. Das ist normal, Sie müssen nichts tun. Der erste Lauf
braucht Internet, weil Pakete geladen werden.

Wenn beide Testläufe grün sind, ist alles bereit.

### Falls etwas nicht klappt

- **Windows, PowerShell meldet bei `npm` „Ausführung von Skripts ist deaktiviert“:**
  Geben Sie stattdessen `npm.cmd ci` und `npm.cmd test` ein.
- **Eine Fehlermeldung schlägt vor, `package-lock.json` zu löschen:** Bitte nicht
  löschen. Meist ist Node.js zu alt, siehe Schritt 1.
- **Sonst:** Schicken Sie uns die Fehlermeldung und die Ausgabe von
  `dotnet --list-sdks` und `node -v`. Dann klären wir das vor dem Workshop.

## Aufbau

| Ordner | Inhalt |
|---|---|
| `src/Bestellservice` | C#-Code: Bestellverarbeitung, Rabattberechnung |
| `tests/Bestellservice.Tests` | xUnit-Tests |
| `ts/` | TypeScript-Variante der Preisberechnung (Vitest) |
| `uebungen/` | Aufgabenblätter der drei Übungen, Antworten des Fachbereichs für Übung 3, Bonus |
| `bonus/` | Eigenes kleines Projekt für die Bonus-Aufgabe (eigene Tests, eigene Daten) |
| `material/` | Checkliste für KI-generierten Code, Team-Regeln |
| `CLAUDE.md`, `.github/copilot-instructions.md` | Projektregeln für die KI |
| `.claude/skills/abschluss/` | Beispiel-Skill: Tests, Prüfung gegen Regeln und Checkliste, Commit-Vorschlag |
| `.claude/commands/`, `.github/prompts/` | Beispiel für einen eigenen Command |

## Übungen

1. [Refactoring mit KI führen](uebungen/01-refactoring.md)
2. [Tests und Pull-Request-Review](uebungen/02-tests-review.md)
3. [Eine Funktion mit Agenten umsetzen](uebungen/03-agenten-ablauf.md), danach: [Ihr erster Skill](uebungen/03-eigener-skill.md)

Jede Übung hat Zusatzstufen für alle, die schneller fertig sind. Für besonders
Schnelle gibt es eine harte Zusatzaufgabe: [Bonus · Reif für die Freigabe?](uebungen/04-bonus-freigabe.md).

Arbeiten Sie bitte auf einem eigenen Branch, zum Beispiel mit Ihrem Kürzel.

## Während des Workshops

### Fragen-Parkplatz und Mitmachen

Öffnen Sie im Browser, am Handy oder am Laptop:
**[ki-fit.com/workshop/live](https://ki-fit.com/workshop/live)**

Den Zugangscode sehen Sie im Workshop am Beamer. Auf der Seite können Sie
jederzeit Fragen stellen und mit dem Daumen für Fragen anderer abstimmen. Im
Laufe des Tages nutzen wir sie auch für die Teamregeln, Ihren nächsten Schritt
und Ihre Rückmeldung zum Workshop.

### Eigenen Branch anlegen

```bash
git checkout -b <ihr-kürzel>
```

### Nützliche Befehle

| Wofür | Claude Code | GitHub Copilot |
|---|---|---|
| Auslastung des Kontexts sehen | `/context` | Anzeige im Chat |
| Verlauf zusammenfassen | `/compact` | „Zusammenfassen“ im Chat |
| Neu beginnen | `/clear` | neuer Chat |
| Modell wählen | `/model` | Modellauswahl im Chat |
| Erst einen Plan zeigen lassen | Plan-Modus (Umschalt+Tab) | im Agent-Modus um einen Plan bitten |
| Beispiel-Skill aufrufen | `/abschluss` | siehe [Ihr erster Skill](uebungen/03-eigener-skill.md) |

### Links aus dem Workshop

- Fragen-Parkplatz: [ki-fit.com/workshop/live](https://ki-fit.com/workshop/live)
- Sicherheitsprüfung als Skill (Cloudflare): [github.com/cloudflare/security-audit-skill](https://github.com/cloudflare/security-audit-skill)

## Wichtig

Bitte geben Sie in den Übungen keine vertraulichen Projekt- oder Kundendaten
in KI-Werkzeuge ein. Dieses Repo enthält ausschließlich Beispielcode.
