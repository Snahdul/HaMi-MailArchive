# Ubiquitous Language – V0.1

Initial vocabulary for S01. Terms define domain concepts, not C# types, persistence formats or final operation contracts. Extend only when required by an approved story or contract.

| Term | Meaning |
|---|---|
| OriginalMessage | Complete original byte sequence supplied at the defined acquisition boundary, including attachments. No MIME reserialization. |
| ArchiveIdentity | Identity of a logical archive entry, independent of Message-ID and content digest. |
| SourceIdentity | Identity of a message within its source scope; for IMAP, account, folder, UIDVALIDITY and UID. Exact account/folder semantics are specified in #4. |
| ContentIdentity | Content-derived identification information (SHA-256); digest equality alone does not establish source identity or prove byte equality. |
| Provenance | Traceable origin of an archived message. |
| ArchiveEnvelope | Proposed domain unit associating original message, identity and provenance; no physical serialization format is implied. |
| IdentityConflict | Incompatible original bytes associated with an existing SourceIdentity; exact result semantics belong to the contract. |
| Immutability | The application does not modify a preserved original. |
| Integrity | Stored original bytes match the expected original bytes. |
| Fixity Checking | Verification against a trusted expected integrity reference. |
| Completeness | All bytes of the supplied original are preserved; mailbox completeness is a separate, later contract. |
| Idempotency | Repeating an equivalent archival request does not create another logical entry or change the established ArchiveIdentity. Repeated success still requires the applicable verification guarantee. |
| Durability | Confirmed persistence survives the failure conditions explicitly defined by its contract. |
| Consistency | Required invariants across original bytes, provenance, references and archive state hold. |
| Recoverability | Required original bytes and provenance can be restored within defined failure boundaries. |
| Reconciliation | Resolution of incomplete, conflicting or unknown persistence outcomes without guessing success. |
| Fail-safe Processing | No unverified persistence outcome is reported as archival success. |
| Atomicity | All-or-nothing effects within an explicitly specified boundary; no cross-store atomic transaction is assumed. |
| Failure Atomicity | No prohibited externally visible partial effects after a failed operation, within its defined contract boundary. |

The scope and evidence for durability, consistency, recoverability and failure atomicity must be established by the relevant contracts. They are not blanket infrastructure guarantees.
