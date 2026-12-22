# Better Passion

Better Passion ist ein RimWorld-Mod, der die Leidenschafts-Symbole (Passions) im Arbeitstab besser sichtbar macht – durch angepasste Icons und besser unterscheidbare Farben.

## Funktionen

- Angepasste Icons für Minor- und Major-Passions im Arbeitstab
- Besser unterscheidbare Farben
- Unterstützt RimWorld 1.5, 1.6 und 1.7

## Kompatibilität

- Kompatibel mit `[FSF] Complex Jobs`
- Nicht kompatibel mit `Vanilla Expanded Skills`

## Abhängigkeiten

| RimWorld-Version | Benötigte Abhängigkeiten |
| --- | --- |
| 1.7 | Harmony (`brrainz.harmony`) |
| 1.5, 1.6 | Harmony sowie einer der folgenden Mods: Graphics Settings+, Performance Fish oder `[Silerra] High quality textures` |

Die zusätzlichen Texturmods werden für 1.5 und 1.6 wegen der dynamischen Abhängigkeit nicht regulär in `About.xml` eingetragen, sondern zur Laufzeit geprüft.

## Installation

### Steam Workshop

Abonniere den Mod im [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3455715769) und aktiviere ihn zusammen mit den benötigten Abhängigkeiten.

### Manuell

1. Lade das Release-ZIP von der [Releases-Seite](https://github.com/Silerra/BetterPassion/releases) herunter.
2. Entpacke den Ordner `BetterPassion` in den `Mods`-Ordner von RimWorld.
3. Aktiviere den Mod zusammen mit Harmony (und gegebenenfalls einem der Texturmods für 1.5/1.6).

Der Ordner muss anschließend unter anderem `About/About.xml` enthalten.

## Entwicklung

Voraussetzungen: .NET SDK

```sh
dotnet build src/BetterPassionIcons.csproj -p:RimWorldVersion=1.7
```

Der aktuelle 1.7-Release wird mit diesem Befehl gebaut. Die DLLs für 1.5 und 1.6 werden für das Release unverändert aus dem Repository übernommen.

Der Ordner `publish/` ist gitignoriert und enthält das zusammengestellte Mod-Paket aus `About/`, `1.5/`, `1.6/`, `1.7/` und `Textures/`.

## Projektstruktur

| Pfad | Inhalt |
| --- | --- |
| `About/` | Mod-Metadaten, Icons und Vorschaubild |
| `1.5/`, `1.6/`, `1.7/` | Versionsspezifische Assemblies und Definitionen |
| `Textures/` | Texturen und Icons |
| `src/` | C#-Quellcode |
| `publish/` | Zusammengestelltes Mod-Paket für Releases (gitignoriert) |
| `workshop/` | Texte und Changelogs für den Steam Workshop |
