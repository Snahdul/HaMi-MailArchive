# Engineering-Konventionen

Kandidat zur Owner-Abnahme. Grundlage: [MANIFEST.md](MANIFEST.md) und die HaMi-Engineering-Methodik.

- Ziele, Scope, Verträge und Akzeptanzkriterien vor Umsetzung im zuständigen Issue dokumentieren.
- Coordinator spezifiziert und prüft; Test erzeugt unabhängige Akzeptanzorakel und RED-Prüfbasis; Development implementiert unter Erhalt der Prüfbasis; Owner entscheidet über Freigaben.
- Nach einmaliger Initialisierung Änderungen in Issue-bezogenen Branches und regulären Pull Requests nach developer, anschließend nach main integrieren; Freigaben und revisionsgebundene Nachweise dokumentieren. Branch-Synchronisation nach Integration verifizieren. main ist durch protect-main geschützt; developer ist Integrationsbranch, Fast-forward-Synchronisation bleibt möglich. Owner-Freigabe bleibt auch dort verbindlich.
- Nur relevante, risikogerechte Prüfungen ausführen. RED/GREEN, Regression, Prüfbasisidentität und Nachweisgrenzen nachvollziehbar belegen. Keine nicht ausgeführten Prüfungen als bestanden deklarieren.
- Technische Referenz für erste Implementierung: net11.0, Nullable und ImplicitUsings aktiv, CS8509 und CS8655 als Fehler, warnungsfreier Build, stabile SDK-Version ohne Preview, MSTest und Microsoft Testing Platform. Konkrete Versionen und Restore-/Lockfile-Konventionen beim ersten Codebedarf verifizieren und festlegen.
- Zugangsdaten, Tokens, Lizenzschlüssel, private Nachrichten und sensible Inhalte gehören weder in Git noch in Issues, Logs oder Testartefakte. Tests mit synthetischen Nachrichten; reale Postfachzugriffe nur gesondert autorisiert und isoliert.
- Keine eigenmächtige Erweiterung von Scope, Rechten, Publikationsumfang oder Infrastruktur.

Referenzen (gelesener Stand 13.12.2026):
- [HaMi Agentic Engineering – CONTRIBUTING](https://github.com/Snahdul/HaMi-Agentic-Engineering/blob/main/CONTRIBUTING.md), Blob `3bb7c098eea0130aa6fb844aa56837f99ce152e3`
- [Directory.Build.props](https://github.com/Snahdul/HaMi-Agentic-Engineering/blob/main/Directory.Build.props), Blob `dea0eae7c116c4c7764a784c4fcc7cb614c1fa00`
- [global.json](https://github.com/Snahdul/HaMi-Agentic-Engineering/blob/main/global.json), Blob `f01b1c714b6bedc285383cbe19cff4844f18edd7`
- [HaMi Knowledge – MANIFEST](https://github.com/Snahdul/HaMi-Knowledge/blob/main/MANIFEST.md), Blob `86ae2c3d0f990965ce9d1dd7455390cc409484dc`

## Issue-System

Die Roadmap definiert fachliche Entwicklungsziele (M0–M5); zusätzliche GitHub-Milestone-Objekte werden nicht geführt. Parent-Issues und abgegrenzte Teilaufträge mit expliziten Abhängigkeiten bilden die Arbeitsstruktur. Native Sub-Issues und Dependencies werden bei Bedarf verwendet, andernfalls werden die Beziehungen eindeutig im Issue dokumentiert. Die Engineering-Auftrags- und PR-Vorlagen werden unverändert aus HaMi Agentic Engineering übernommen.

Die bestehende HaMi-Methodik für GitHub Projects und Statussteuerung wird wiederverwendet, sobald Ziel-Project und erforderliche Autorisierung verifiziert sind. Einbindung und Statusautomation werden nicht mit der fachlichen Abnahme gleichgesetzt. Keine neue privilegierte Automation oder Token-Berechtigung auf Vorrat.

- [Engineering-Workflow](https://github.com/Snahdul/HaMi-AI-Engineering/blob/main/docs/methodology/workflow.md)
- [Project-Statusautomatisierung](https://github.com/Snahdul/HaMi-AI-Engineering/blob/main/docs/methodology/project-status-automation.md)

## Story-driven Engineering

Fachlicher Nutzen wird als Story mit stabilen Anforderungskennungen und englischer Ubiquitous Language spezifiziert. Selektives DDD und Specification by Example (BDD/Gherkin) ergänzen Design by Contract, ATDD/TDD und Vertical Slices. Fachliche Begriffe werden bedarfsorientiert im [Glossar](docs/GLOSSARY.md) definiert. Gherkin-Szenarien besitzen stabile Akzeptanzkennungen; konkrete Verträge, unabhängige Testorakel, RED/GREEN und revisionsgebundene Nachweise werden in den zuständigen Issues verknüpft. Eine deklarative Spezifikation ist noch kein ausführbarer Test. Ein zusätzliches BDD-Framework wird nur nach konkretem Bedarf und Owner-Freigabe eingeführt. Teilaufträge werden erst bei Bedarf disponiert; der Story-Abschluss erfordert die übergreifende Akzeptanz am tatsächlichen Integrationsstand.
