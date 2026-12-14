# HaMi MailArchive – Manifest V0.1

Status: Kandidat zur Owner-Abnahme | 14. Dezember 2026

## Mission

HaMi MailArchive ist eine eigenständige, schlanke Anwendung zur langfristigen Archivierung von E-Mails aus mehreren Postfächern. Datenintegrität, Vollständigkeit, Wiederherstellbarkeit und nachvollziehbare Verarbeitung haben Vorrang vor Funktionsumfang.

**Eine Nachricht darf niemals als erfolgreich archiviert gelten, solange ihre vollständige, unveränderte und wiederherstellbare Persistenz nicht nachgewiesen wurde.**

## Fachlicher Umfang

IMAP-Abruf aus mehreren Postfächern einschließlich OAuth2 für Microsoft-Postfächer; unveränderte Archivierung vollständiger Originalnachrichten einschließlich Anhängen; nachvollziehbare Herkunft; initiale und inkrementelle Synchronisation; Integritäts- und Vollständigkeitsprüfung; Suche nach Absender, Empfänger, Datum, Betreff und Nachrichtentext; Anzeige von Nachrichten und Anhängen; Export als EML. Vollständigkeit gilt ausschließlich innerhalb eines explizit definierten, tatsächlich erfassbaren Bestands. Kontrollierte Postfachbereinigung folgt erst in M5 nach nachgewiesener Archivierung und Wiederherstellbarkeit.

## Architektur und Technologien

| Verantwortung | Festlegung |
|---|---|
| Sprache und Plattform | C#, .NET 11 |
| Architektur | Modularer Monolith |
| IMAP / MIME | MailKit / MimeKit |
| Datenbank / Zugriff | PostgreSQL / Npgsql |
| Volltextsuche | PostgreSQL Full Text Search |
| Benutzeroberfläche | Blazor Server, Syncfusion Blazor |
| Hintergrundverarbeitung | .NET Hosted Services |
| Integrität | SHA-256 |
| Originalspeicherung | EML-Dateien |
| Betrieb | Docker, bestehende HaMi-Infrastruktur |
| Backup | Bestehende HaMi-Backup-Infrastruktur |
| Versionsverwaltung und Koordination | GitHub, GitHub Issues |

Fachliche Verantwortlichkeiten: Mail Acquisition, Archive Persistence, Archive Verification, Mail Synchronization, Archive Search und Archive Access. Benutzerzugriff und Hintergrundverarbeitung laufen innerhalb derselben Anwendung. Syncfusion bleibt auf die Präsentationsschicht begrenzt. Technische Abstraktionen entstehen aus konkretem Bedarf.

Stabile Releases sind grundsätzlich zu bevorzugen. Syncfusion Blazor wird in der aktuellsten stabilen, kompatiblen Version zum Integrationszeitpunkt eingesetzt. Vorabversionen (Alpha, Beta, Preview, RC, Nightly) erfordern explizite Owner-Freigabe. Paketversionen werden nach Kompatibilitätsprüfung explizit festgeschrieben; keine Floating Versions. Aktualisierungen erfolgen kontrolliert; Abweichungen werden persistent begründet. Syncfusion-Lizenz- und Distributionsbedingungen sind vor Integration zu klären.

## Speicherung und Identität

Originalnachrichten werden bytegetreu als EML-Dateien auf der bestehenden HaMi-Speicherinfrastruktur abgelegt. Keine erneute MIME-Serialisierung, separate Anhangsspeicherung, physische Deduplizierung oder Kompression in der initialen Version. Originale bleiben mit Standardwerkzeugen unabhängig von der Anwendung lesbar.

PostgreSQL speichert Archividentitäten, Herkunft, Postfach- und Ordnerzuordnungen, Metadaten, Integritätsinformationen, Synchronisationszustände, Dateireferenzen und Suchindizes, aber keine zusätzlichen vollständigen Originale.

Datei- und Datenbankpersistenz müssen durch Verträge, kontrollierte Abläufe und Wiederanlaufmechanismen konsistent gehalten werden. Unbekannte Persistenzausgänge sind weder Erfolg noch sicherer Misserfolg. Die Anwendung ermöglicht konsistente Sicherung, Wiederherstellung und anschließende Integritätsprüfung; Backup und Storage-Verwaltung bleiben Infrastrukturverantwortung.

Archive Identity, Source Identity und Content Identity sind getrennt. Message-ID ist Metadatum, kein eindeutiger Primärschlüssel. IMAP-Quellidentität berücksichtigt Konto, Ordner, UIDVALIDITY und UID. SHA-256 dient der Integrität und ist nicht alleinige Grundlage fachlicher Nachrichtenidentität. Die genaue Semantik wird vertraglich spezifiziert.

## Engineering

Human-led, Issue-driven, Design by Contract, ATDD/TDD, unabhängige Akzeptanzorakel, Separation of Concerns, Single Responsibility, YAGNI, Evolutionary Architecture, Secure by Design und Fail-safe Processing. Verträge definieren Preconditions, Postconditions und Invarianten; ResultSets sind vollständig und disjunkt. Fehler- und Cancellation-Semantik sowie Idempotenz und Wiederanlauf werden explizit behandelt. Development erhält die unabhängige Prüfbasis unverändert. Owner, Coordinator, Test und Development sind getrennte Verantwortlichkeiten. Verträge, Entscheidungen, Nachweise, Freigaben und Nachweisgrenzen werden in GitHub persistent dokumentiert. Chatverläufe ersetzen keine Projektartefakte.

Repository: `Snahdul/HaMi-MailArchive` (public); Namespace `HaMi.MailArchive`; `main`, `developer`, Issue-bezogene Arbeitsbranches, reguläre Pull Requests. Git-Objektformat SHA-1; SHA-256 für fachliche Integrität und Engineering-Artefakte. Publikation, Integration und Scope-Erweiterungen erfordern Owner-Freigabe. Quellcode unter MIT; Drittanbieterkomponenten behalten ihre Lizenzbedingungen.

Öffentlich sind Quellcode, freigegebene Entwicklungsdokumentation, synthetische Testnachrichten und bereinigte Nachweise. Reale E-Mails, Anhänge, personenbezogene Mailmetadaten, Zugangsdaten, Tokens, Lizenzschlüssel und vertrauliche Betriebsdaten bleiben privat. Diese Grenze gilt auch für Historie, Issues, Pull Requests, Logs und CI-Artefakte.

## Milestones

| Milestone | Verantwortung |
|---|---|
| M0 – Project Foundation | Repository, Manifest, Engineering-Konventionen |
| M1 – Archive Foundation | Nachrichtenidentität, Originalspeicherung, Persistenz, Integrität |
| M2 – Mail Acquisition | IMAP, OAuth2, Synchronisation |
| M3 – Archive Access | Metadaten, Suche, Anzeige, Export |
| M4 – Production Readiness | Betriebsintegration, Backup- und Wiederherstellungsnachweis |
| M5 – Mailbox Cleanup | Kontrollierte Bereinigung nach nachgewiesener Archivierung |

Details: [Roadmap](docs/ROADMAP.md).

## Nicht-Scope

Kein E-Mail-Client, Versand oder DMS; keine Mandantenfähigkeit, komplexe Benutzer-/Rechteverwaltung, physische Deduplizierung, automatische Klassifizierung, komplexe Archivierungsregeln, gesetzlich zertifizierte Revisionssicherheit, Journaling, OCR, RAG, Embeddings, Sprachmodelle, Agent Frameworks, HaMi Agentic Engineering Foundation, Microservices, Plugin-Systeme, eigene Backup- oder Storage-Verwaltung oder automatisierte Postfachlöschung vor M5.
