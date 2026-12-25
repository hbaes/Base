# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Überblick

.NET-Basisbibliotheken (net10.0), die als einzelne NuGet-Pakete ausgeliefert werden. Es gibt keine ausführbare Anwendung. Tests liegen in `tests/Base.Tests` (xUnit v3).

## Befehle

```powershell
# Build ohne Paketerzeugung (zum Prüfen von Änderungen)
dotnet build Base.slnx -p:GeneratePackageOnBuild=false

# Falls nuget.org nicht als Quelle eingerichtet ist (NU1101/NU1102)
dotnet build Base.slnx -p:GeneratePackageOnBuild=false -p:RestoreSources=https://api.nuget.org/v3/index.json

# Einzelnes Projekt
dotnet build src/Base/Base.csproj -p:GeneratePackageOnBuild=false

# Alle Tests
dotnet test --solution Base.slnx -p:GeneratePackageOnBuild=false

# Einzelne Testklasse
dotnet test --project tests/Base.Tests/Base.Tests.csproj -p:GeneratePackageOnBuild=false --filter-class Base.Tests.Helpers.StreamHelperTests
```

- **Ein normaler `dotnet build` erzeugt Pakete:** Alle Projekte setzen `GeneratePackageOnBuild` und legen die `.nupkg` im fest eingetragenen Pfad `C:\Users\Public\_nugetRepository\` ab.
- **Tests:** `global.json` schaltet `dotnet test` auf die Microsoft Testing Platform um. Projekt und Solution müssen deshalb mit `--project` bzw. `--solution` angegeben werden.
- **Versionen:** `<Version>` folgt dem Schema `1.yyyy.Mdd.Hmm` (`IncrementVersionOnBuild`). Im Repo gibt es kein Target dafür; `dotnet build` erhöht die Version nicht.
- Der Build liefert mehrere hundert Warnungen (vor allem CA1507 und Nullable-Warnungen CS86xx). Das ist der Bestand, nicht die Folge einer neuen Änderung.

## Architektur

- `Base`: Kernbibliothek, enthält fast den gesamten Code.
- `Base.log4Net` und `Base.Serilog`: Logging-Anbindungen, referenzieren `Base`.
- `Base.EFCore`: eigenständig, **ohne** Referenz auf `Base`. Enthält `IsReadOnly()`-Erweiterungen für Entity- und Property-Builder.

### Logging muss zuerst initialisiert werden

`ApplicationLogging.LoggerFactory` (`src/Base/Logging/ApplicationLogging.cs`) ist der statische Einstiegspunkt, Standardwert ist `NullLoggerFactory` (keine Ausgabe). `Argument`, `StringHelper`, `ObjectHelper`, `ExceptionHelper`, `SingletonBase<T>` und `LogHelper` (log4Net) holen sich ihren Logger daraus einmalig in statischen Feldern. Anwendungen müssen die Factory deshalb setzen, bevor eine dieser Klassen erstmals verwendet wird (auch indirekt, z. B. über `StringExtensions`). Sonst behält die Klasse dauerhaft den Null-Logger und protokolliert ohne Fehlermeldung nichts.

`ILoggerExtensions` ergänzt `ILogger` um Kurzformen (`Debug`, `Info`, `Warn`, ...) und um `LogEnter`/`LogLeave`. Das parameterlose `LogEnter()` ermittelt den Aufrufer über `StackFrame(1)` und muss deshalb direkt aus der zu protokollierenden Methode aufgerufen werden.

`src/Base.Serilog/Logging/Helpers/LogHelper.serilog.cs` ist ein leerer Platzhalter und per `Compile Remove` vom Build ausgeschlossen.

### Muster

- **Helper und Extensions:** Die Logik liegt meist in statischen `XyzHelper`-Klassen (`Helpers/`), die Extension-Methoden (`Extensions/`) sind dünne Wrapper darum.
- **Partial Classes nach Thema:** Große Klassen sind auf Dateien wie `StringHelper.Format.cs` oder `ObjectHelper.To.cs` verteilt. Neue Methoden gehören in die thematisch passende Datei.
- **Namespaces folgen nicht durchgängig der Ordnerstruktur:** Die meisten Typen liegen direkt in `Base`, Textfunktionen in `Base.Text`, Interfaces meist in `Base.Interfaces`. Vor dem Anlegen einer Datei den Namespace der Nachbardateien prüfen.
- **`Argument`:** Eigene Parameterprüfung, die Fehler vor dem Werfen protokolliert. Aufruf mit Name und Wert oder als Expression: `Argument.IsNotNull(() => param)`.
- **Alte Compiler-Symbole:** `NETFX_CORE`, `PCL`, `SILVERLIGHT` und `XAMARIN` werden in keinem Projekt definiert. Aktiv sind nur die Zweige für `NET`.

## Code-Stil

Maßgeblich ist `.editorconfig`: durchgängig `var`, kein `this.`, keine Throw-Expressions, öffnende Klammern in eigener Zeile.
