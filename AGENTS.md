# Better Passion

## Abhängigkeiten nach RimWorld-Version

- **1.5 und 1.6 (Unity):** Zusätzlich zu Harmony braucht Better Passion mindestens
  einen dieser Mods: Graphics Settings+, Performance Fish oder
  [Silerra] High quality textures. Die entsprechende Meldung in den vorhandenen
  DLLs ist beabsichtigt.
- **1.7 (Waylith):** Harmony genügt. Die zusätzliche Abhängigkeit von einem
  Texturmod ist hier entfallen.
- Der aktuelle gemeinsame Quellcode prüft nur Harmony. Für ein 1.7-Release
  deshalb nur die 1.7-DLL neu bauen und für das Paket die vorhandenen 1.5- und
  1.6-DLLs übernehmen. Die älteren DLLs erst aus diesem Quellstand neu bauen,
  wenn er die Abhängigkeiten für 1.5 und 1.6 wieder versionsabhängig prüft.
