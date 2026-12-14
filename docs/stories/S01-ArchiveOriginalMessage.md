# S01 – Archive an Original Message

Version 0.1 – acceptance specification candidate, revision 2. Tracking: [#5](https://github.com/Snahdul/HaMi-MailArchive/issues/5).

As an archive operator, I want to preserve and retrieve complete original email messages together with their provenance, so that their integrity and recoverability can be verified.

## Scope

First M1 vertical slice, using synthetic original bytes and an explicit source identity. Preserve, verify, retrieve and recover within a defined failure boundary. No live mailbox access, IMAP acquisition, OAuth2, UI, search or mailbox cleanup. No dependency on an agent framework. Physical envelope format, storage layout, transaction protocol and implementation types are not prescribed here.

## Requirements

| ID | Property | Observable requirement |
|---|---|---|
| R01 | Identity | ArchiveIdentity, SourceIdentity and ContentIdentity are distinguished; distinct source messages are not merged merely because their bytes or Message-ID coincide. |
| R02 | Provenance | A retrieved archive entry retains the correct source identity. |
| R03 | Immutability | An equivalent or conflicting archival request must not modify or overwrite an existing original. |
| R04 | Integrity | Retrieved bytes match the independent expected original; corruption is detected. |
| R05 | Completeness | The complete supplied byte sequence, including attachments, is preserved without truncation or reserialization. |
| R06 | Idempotency | Repetition with the same source identity and original bytes retains the established archive identity and creates no additional logical entry. |
| R07 | Durability | A confirmed archival result survives the failure cases defined by the persistence contract. |
| R08 | Consistency | At verified archival success, the required original, provenance and archive references satisfy their contract invariants. Incomplete or conflicting state is not exposed as a verified archive entry; a detected integrity violation invalidates a verified integrity claim. |
| R09 | Recoverability | Original and provenance can be recovered and verified within the defined failure boundary. |
| R10 | Fail-safe Processing | Known failure, unknown outcome and verified success are distinguished; unresolved outcomes do not imply success. |

## Central invariant

An original message must never be reported as successfully archived until its complete, unmodified and recoverable persistence has been demonstrated within the defined contract and evidence boundaries.

## Acceptance traceability

| Scenario | Requirements | Independent oracle |
|---|---|---|
| AT-S01-01 | R01 R02 R04 R05 R08 R10 | Assert positive archival success; compare retrieved bytes to independent synthetic fixture (including attachment), provenance to input and persistence/consistency evidence to contract. |
| AT-S01-02 | R01 R03 R06 R08 R10 | Assert verified successful replay for a healthy archive; compare identity, logical entry count, original bytes and applicable write-effect evidence before and after repeat. |
| AT-S01-03 | R01 R02 R04 R10 | Assert both archival results are successful; distinct source/entry identities and correct retrieved bytes for both. |
| AT-S01-04 | R01 R03 R08 R10 | Assert conflict result; compare original, provenance and logical entry count and check for prohibited overwrite effects. |
| AT-S01-05 | R04 R08 R10 | Controlled corruption and independently expected bytes; no verified integrity claim. |
| AT-S01-06 | R08 R10 | Independently induced known failure; compare verified-entry state before and after the operation and assert known failure, not success. |
| AT-S01-07 | R08 R10 | Controlled unknown outcome; no verified success or assertion of known rollback; reconcile against actual durable state. |
| AT-S01-08 | R02 R04 R09 | Explicit recovery from a contract-defined recoverable state; compare recovered original bytes, archive identity and provenance to independent expectations. |
| AT-S01-09 | R02 R04 R07 | After confirmed archival, induce a contract-defined durability failure and restart; verify original, identity and provenance without resubmission or restoration from an external backup. |
| AT-S01-10 | R03 R04 R06 R08 R10 | Independently corrupt the stored original, replay the identical request, assert no unverified success, compare entry count and check for prohibited overwrite effects. |

See [Gherkin specification](S01-ArchiveOriginalMessage.feature) and [glossary](../GLOSSARY.md). Acceptance scenarios are declarative; no executable bindings, RED or GREEN evidence exist yet.

## Contract and test dispositions

Issue #4 – Message Identity is the first child assignment. Its contract must distinguish missing/duplicate Message-ID, UIDVALIDITY changes, source identity conflict, repetition and digest equality without assuming byte equality. These are contract-level scenarios, not additional completed story tests.

Subsequent Envelope, Persistence, Verification, Recovery and Retrieval assignments are commissioned as needed. Define exact failure models, reconciliation outcomes (including verification of the actual durable state), successful replay verification, consistency boundaries, observable write-effect oracles and native test environments before executable acceptance tests. Durability (AT-S01-09) concerns survival of confirmed persistence without resubmission or external backup restoration. Recoverability (AT-S01-08) concerns an explicit recovery operation from a defined recoverable state. Normal retrieval and known failure before persistence do not independently demonstrate either property. A repeat against damaged or unverified storage must not yield unverified success. Do not equate retrieval alone with proof of disaster recovery. Broader backup/restore guarantees belong to M4 unless required by the agreed first-slice failure boundary.

Independent Test responsibility maps scenario IDs to immutable test oracles, produces RED evidence before implementation, and retains the test basis during Development. TDD drives minimal implementation; acceptance is at the integrated slice. No specific BDD runner or framework is selected. Owner approval of concrete contracts and integration remains mandatory.
