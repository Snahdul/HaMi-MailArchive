# Engineering-Roadmap V0.1

Kandidat zur Owner-Abnahme. Grundlage: [Manifest](../MANIFEST.md). Arbeitspakete sind Planungsrahmen, keine vorweggenommenen fachlichen Verträge.

| Milestone | Arbeitspakete | Abnahmeziel |
|---|---|---|
| M0 – Project Foundation | Public Repository, Manifest, Engineering-Konventionen, Lizenz, Publikationsgrenzen, Branch-Schutz | Persistente Entwicklungsgrundlage |
| M1 – Archive Foundation | Message Identity, Original Message Storage, Archive Persistence, Archive Verification, Persistence Recovery | Synthetische Originale nachweisbar archivieren, verifizieren und byteidentisch auslesen |
| M2 – Mail Acquisition | Mailbox Access, Raw Message Acquisition, Microsoft OAuth2, Mailbox Synchronization, Multi-Mailbox Processing | Definierten Testbestand mehrerer Postfächer vollständig und ohne beabsichtigte Änderung erfassen |
| M3 – Archive Access | Metadata Extraction, Search Projection, Archive Query, Blazor/Syncfusion, sichere Anzeige, Attachment Access, EML Export | Nachrichten finden, sicher anzeigen und unverändert exportieren |
| M4 – Production Readiness | Docker, HaMi-Integration, Monitoring, Backup Consistency, Disaster Recovery, produktive Bestandsarchivierung nach Freigabe | Isolierter Wiederherstellungsnachweis; Freigabegrenze für regulären Produktivbetrieb |
| M5 – Mailbox Cleanup | Cleanup Eligibility, Löschfreigabe, Mailbox Cleanup, Cleanup Verification | Ausschließlich autorisierte, nachweisbar wiederherstellbare Nachrichten entfernen |

M0–M5 sind fachliche Roadmap-Meilensteine, keine zusätzlichen GitHub-Milestone-Objekte. Die operative Steuerung erfolgt über das HaMi Issue-System.

M5 ist optional und nachgelagert. Erstes fachliches Engineering-Issue nach M0: Message Identity V0.1.

## Relevante Patterns

Preservation Master, Fixity Checking, Provenance Tracking, Immutable Storage (Anwendungsinvariante), Idempotent Processing, Staged Persistence, Reconciliation, Checkpointing, Bounded Retry, Read-only Acquisition, Derived Read Model, Fail-safe Processing, Least Privilege und Vertical Slice.

Die konkrete Auswahl und Semantik werden in den zuständigen Issues vertraglich festgelegt. Kein Saga-Framework, Message Broker, Event Sourcing oder zusätzliche Infrastruktur ohne Bedarf.

## Prüfstrategie und offene technische Fragen

- M1: getrennte Identitäten, Message-ID-Kollisionen und fehlende Message-ID, UIDVALIDITY-Wechsel, wiederholte Source Identity, Inhaltskonflikt; kontrollierte Originalpersistenz ohne erneute MIME-Serialisierung. Dateilayout, Persistenz-/Recovery-Protokoll und native Durability-Garantien verifizieren. Fehlerfälle: voller Datenträger, Datenbankausfall, unbekannter Commit-Ausgang, Prozessabbruch, fehlende oder beschädigte Datei.
- M2: IMAP-UID-Lücken, Ordneridentität und Umbenennung, UIDVALIDITY, Erfassungsgrenze und sichere Checkpoints; OAuth2-Registrierung, Token-Persistenz und Ablauf. Keine Synchronisationserfolgsmeldung bei nicht geklärten erforderlichen Nachrichten.
- M3: abgeleitete Suchprojektion, Fehler in MIME-Verarbeitung dürfen Originale nicht verändern; unsichere HTML-Inhalte, externe Ressourcen, Anhänge und Pfade kontrolliert behandeln. Syncfusion-Lizenzierung vor Integration klären.
- M4: gemeinsame Konsistenz von Originalspeicher und PostgreSQL bei Backup und Restore, RPO/RTO, Isolation und Integritätsprüfung. Tatsächliche HaMi-Storage-Garantien sind noch zu verifizieren.
- M5: Löschkriterien und Freigabe separat vertraglich definieren.

ATDD/TDD, unabhängige Akzeptanzorakel, native Integration, Fault Injection, Recovery-, Security-, End-to-End- und Restore-Tests werden risikogerecht eingesetzt. Mocks allein belegen keine tatsächliche Persistenz.

## Referenzen

- [NDSA Levels of Digital Preservation](https://www.ndsa.org/publications/levels-of-digital-preservation/)
- [Library of Congress – Email](https://www.loc.gov/preservation/resources/rfs/email.html)
- [RFC 9051 – IMAP4rev2](https://www.rfc-editor.org/rfc/rfc9051.html)
- [RFC 5322 – Internet Message Format](https://www.rfc-editor.org/rfc/rfc5322.html)
- [RFC 9700 – OAuth 2.0 Security Best Current Practice](https://www.rfc-editor.org/rfc/rfc9700.html)
- [Microsoft – IMAP OAuth2](https://learn.microsoft.com/en-us/exchange/client-developer/legacy-protocols/how-to-authenticate-an-imap-pop-smtp-application-by-using-oauth)
- [Microsoft – Compensating Transaction pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/compensating-transaction)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/17/)
- [Npgsql Documentation](https://www.npgsql.org/doc/basic-usage.html)
- [OWASP Cheat Sheet Series](https://cheatsheetseries.owasp.org/)
- [Syncfusion Community License](https://www.syncfusion.com/products/communitylicense)
