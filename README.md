# HaMi MailArchive

A small, integrity-focused email archive for multiple mailboxes.

HaMi MailArchive aims to preserve complete original messages, including attachments, with traceable provenance and verified recoverability. It is not an email client or a document management system.

## Project status

Early development (M0 — Project Foundation). No production-ready software is available yet. Do not rely on this project for archival or mailbox cleanup at this stage.

## Planned capabilities

- Read-only IMAP acquisition, including OAuth 2.0 for Microsoft mailboxes.
- Initial and incremental synchronization across multiple mailboxes.
- Unmodified EML storage, integrity verification and traceable message identity.
- Search, safe message and attachment access, and original EML export.
- Recovery verification before any optional, explicitly authorized mailbox cleanup.

## Technology

C# and .NET 11, MailKit and MimeKit, PostgreSQL and Npgsql, Blazor Server with Syncfusion Blazor, Docker, and SHA-256 integrity verification. The application is designed as a modular monolith.

## Engineering principle

A message must never be reported as successfully archived until its complete, unmodified and recoverable persistence has been demonstrated.

Development follows Human-led AI Engineering, Design by Contract, ATDD/TDD, independent verification and issue-driven development. Reliability takes precedence over feature count.

## License

MIT (project source code). Third-party dependencies remain subject to their own licenses. See [LICENSE](LICENSE).

## Project documentation

- [Project manifest](MANIFEST.md)
- [Engineering roadmap](docs/ROADMAP.md)
- [Contribution guidelines](CONTRIBUTING.md)
- [Security policy](SECURITY.md)
