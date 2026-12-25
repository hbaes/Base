# Roadmap

Entwurf, Stand 2026-12-26. Die Punkte sind aus dem Code, den Build-Warnungen und einer Paketprüfung gegen nuget.org abgeleitet. Die Reihenfolge ist ein Vorschlag, Termine sind nicht festgelegt.

## Erledigt

- [x] Umstellung auf .NET 10
- [x] `ApplicationLogging.LoggerFactory` mit `NullLoggerFactory` als Standardwert
- [x] Solution im Format `.slnx`
- [x] Abhängigkeit von `Microsoft.AspNetCore.Mvc.Core` entfernt, damit auch die Lücken GHSA-c35g-x539-955v (hoch) und GHSA-6527-9fp8-r4x6 (mittel, `WebUtilities`)
- [x] NuGet-Pakete auf den neuesten Stand der 10er-Linie gebracht, `log4net` direkt auf 3.6.0 (keine bekannten Lücken mehr)

## 1. Sicherheit und Fehler

- [ ] **`LogLeave<T>` bei `null` korrigieren.** Ist das Ergebnis `null`, ruft die Methode `result.ToString()` auf und wirft eine `NullReferenceException`.
- [ ] **`StringHelper.GenerateHash` korrigieren.** Laut Dokumentation MD5, tatsächlich `string.GetHashCode()`. Dieser Wert ist in .NET bei jedem Programmstart ein anderer und darf nicht gespeichert oder zwischen Prozessen verglichen werden.
- [ ] **`EncryptString`/`DecryptString` ablösen.** Verwendet DES mit fest im Code hinterlegtem Schlüssel, der zugleich als IV dient. Das bietet keinen wirksamen Schutz. Neue Variante mit AES-GCM und übergebenem Schlüssel anbieten, die alte als `[Obsolete]` markieren und zum Lesen vorhandener Daten vorerst behalten.
- [ ] **Unvollständiges Lesen in `StreamHelper` beheben** (CA2022, 3 Stellen). `Stream.Read` kann weniger Bytes liefern als angefordert; `ReadExactly` verwenden.

## 2. Qualitätssicherung

- [ ] **Testprojekt anlegen.** Es gibt bisher keine Tests. Beginnen mit `StringHelper`, `ObjectHelper`, `Argument` und `StreamHelper`, möglichst vor den Korrekturen aus Abschnitt 1.
- [ ] **CI-Build einrichten** mit Build, Tests und Prüfung auf anfällige Pakete.
- [ ] **Warnungen abbauen** (derzeit rund 380):
  - CA1507 (`nameof` verwenden): 127, weitgehend automatisch behebbar
  - Nullable-Warnungen (CS86xx, CS87xx): rund 220, schrittweise je Datei
  - Danach einzelne Regeln als Fehler einstufen, damit keine neuen dazukommen

## 3. Aufräumen und Modernisieren

- [ ] **Veraltete Serialisierung entfernen** (SYSLIB0050, SYSLIB0051): `FormatterServices` in `SingletonBase<T>`, Serialisierungskonstruktoren der Exceptions, `Type.IsSerializable`. Achtung: `SingletonBase<T>` ruft derzeit keinen Konstruktor auf, eine Umstellung ändert also das Verhalten.
- [ ] **Tote Compiler-Zweige entfernen**: 31 Bedingungen mit `NETFX_CORE`, `PCL`, `SILVERLIGHT` oder `XAMARIN`, davon 28 in `ReflectionExtensions.type.cs`.
- [ ] **Vermutlich ungenutzte Pakete prüfen**: Für `Microsoft.AspNetCore.OpenApi` und `System.Security.Permissions` wurde keine Verwendung gefunden. Per Probe-Build bestätigen und entfernen.
- [ ] **LDAP-Teil abgrenzen**: `LdapExtensions` läuft nur unter Windows (CA1416). Mit `[SupportedOSPlatform("windows")]` kennzeichnen oder in ein eigenes Paket auslagern.
- [ ] **`LogHelper.serilog.cs`** umsetzen oder löschen (leerer Platzhalter, vom Build ausgeschlossen).

## 4. Pakete und Dokumentation

- [ ] **Paketbeschreibungen ergänzen**: Alle vier `readme.txt` sind leer, die `README.md` besteht aus einer Zeile.
- [ ] **Gemeinsame Einstellungen zentralisieren**: `Directory.Build.props` für `Nullable`, Ausgabepfad und Version, `Directory.Packages.props` für Paketversionen.
- [ ] **Versionierung klären**: `IncrementVersionOnBuild` hat bei `dotnet build` keine Wirkung, weil im Repo kein Target dafür existiert.
- [ ] **Ausgabepfad konfigurierbar machen**: `C:\Users\Public\_nugetRepository\` ist in jedem Projekt fest eingetragen.

## Offene Entscheidungen

- Auf .NET 10 (LTS) bleiben oder zusätzlich .NET 11 unterstützen?
- Dürfen Korrekturen das Verhalten bestehender Methoden ändern, oder sollen alte Varianten als `[Obsolete]` erhalten bleiben?
- Bleiben die Pakete im lokalen Verzeichnis, oder sollen sie in einen Feed (z. B. GitHub Packages)?
