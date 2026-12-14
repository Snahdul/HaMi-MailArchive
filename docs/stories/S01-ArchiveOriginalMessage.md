# S01 – Archive an Original Message

Version 0.1 – acceptance specification candidate. Tracking: [#5](https://github.com/Snahdul/HaMi-MailArchive/issues/5).

As an archive operator, I want to preserve and retrieve complete original email messages together with their provenance, so that their integrity and recoverability can be verified.

## Scope

First M1 vertical slice, using synthetic original bytes and an explicit source identity. Preserve, verify, retrieve and recover within a defined failure boundary. No live mailbox access, IMAP acquisition, OAuth2, UI, search or mailbox cleanup. No dependency on an agent framework. Physical envelope format, storage layout, transaction protocol and implementation types are not prescribed here.

## Requirements

| ID | Property | Observable requirement |
|---|---|---|
| R01 | Identity | ArchiveIdentity, SourceIdentity and ContentIdentity are distinguished; distinct source messages are not merged merely because their bytes or Message-ID coincide. |
| R02 | Provenance | A retrieved archive entry retains the correct source identity. |
| R03 | Immutability | An existing original is not overwritten by an equivalent or conflicting request. |
| R04 | Integrity | Retrieved bytes match the independent expected original; corruption is detected. |
| R05 | Completeness | The complete supplied byte sequence, including attachments, is preserved without truncation or reserialization. |
| R06 | Idempotency | Repetition with the same source identity and original bytes retains the established archive identity and creates no additional logical entry. |
| R07 | Durability | A confirmed archival result survives the failure cases defined by the persistence contract. |
| R08 | Consistency | No unverified or conflicting partial entry is reported as successfully archived. |
| R09 | Recoverability | Original and provenance can be recovered and verified within the defined failure boundary. |
| R10 | Fail-safe Processing | Known failure, unknown outcome and verified success are distinguished; unresolved outcomes do not imply success. |

## Central invariant

An original message must never be reported as successfully archived until its complete, unmodified and recoverable persistence has been demonstrated within the defined contract and evidence boundaries.

## Acceptance traceability

| Scenario | Requirements | Independent oracle |
|---|---|---|
| AT-S01-01 | R01 R02 R03 R04 R05 R08 R09 R10 | Compare retrieved bytes to independent synthetic fixture (including attachment), provenance to input and verified persistence evidence to contract. |
| AT-S01-02 | R01 R03 R06 R08 R10 | Compare archive identity, logical entry count and original bytes before and after repeat; verify success conditions. |
| AT-S01-03 | R01 R02 | Distinct source/entry identities and correct retrieved bytes for both. |
| AT-S01-04 | R01 R03 R08 R10 | Conflict result and unchanged original, provenance and logical entry count. |
| AT-S01-05 | R04 R08 R10 | Controlled corruption and independently expected bytes; no verified integrity claim. |
| AT-S01-06 | R07 R08 R10 | Independently induced known persistence failure; inspect visible state and reported outcome. |
| AT-S01-07 | R08 R10 | Controlled unknown outcome; no verified success or assertion of known rollback; reconcile against actual durable state. |
| AT-S01-08 | R07 R09 | Restart/restore under contract-defined failure; byte and provenance comparison to independent fixture. |

See [Gherkin specification](S01-ArchiveOriginalMessage.feature) and [glossary](../GLOSSARY.md). Acceptance scenarios are declarative; no executable bindings, RED or GREEN evidence exist yet.

## Contract and test dispositions

Issue #4 – Message Identity is the first child assignment. Its contract must distinguish missing/duplicate Message-ID, UIDVALIDITY changes, source identity conflict, repetition and digest equality without assuming byte equality. These are contract-level scenarios, not additional completed story tests.

Subsequent Envelope, Persistence, Verification, Recovery and Retrieval assignments are commissioned as needed. Define exact failure models, reconciliation outcomes, successful replay verification, consistency boundaries and native test environments before executable acceptance tests. A repeat against damaged or unverified storage must not yield unverified success. Do not equate retrieval alone with proof of disaster recovery. Broader backup/restore guarantees belong to M4 unless required by the agreed first-slice failure boundary.

Independent Test responsibility maps scenario IDs to immutable test oracles, produces RED evidence before implementation, and retains the test basis during Development. TDD drives minimal implementation; acceptance is at the integrated slice. No specific BDD runner or framework is selected. Owner approval of concrete contracts and integration remains mandatory.
