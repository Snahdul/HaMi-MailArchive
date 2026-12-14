# C02 Archive Envelope V0.1 – independent RED baseline (#13)

Authority: C02 #12 7704348399, Owner E01–E05 7704481022; TD01–TD07 #13 7704718769, Coordinator 7706750480, Owner T02 7707307321. Base 5e2a2af7d5f5f2a805c44222600bafc4d79e44c3, tree 7a86068ee24d69cf7aa83704c04da8b8c21b91e8. C01 remains unchanged and GREEN; 154 retained cases.

| AT-C02 | E-INV / decisions | S01 trace | Independent oracle |
|---|---|---|---|
| 01 | 01–04,06 / E01 E02 E03 | R01 R02 R04 R05 R08 / AT-S01-01 | AT01_AttachmentComposition |
| 02 | 01–05 / E01 E02 E05 | R01 R02 R03 R06 / AT-S01-02/03/04 | AT02_EqualBytesDistinctIdentities, AT02_AT04_SameSourceDifferentBytes |
| 03 | 01–04,06 / E01 E02 E03 | R03 R04 R05 R08 / AT-S01-01/04 | AT03_SnapshotAndExportIsolation, AT03_AT05_AT06_ControlledEnvelopeSurface, compiler constructor/getters |
| 04 | 03/04/06 / E02 E04 | R04 R05 R08 / AT-S01-01 | AT02_AT04_SameSourceDifferentBytes, AT04_InitializedEmpty; retained C01 default admission |
| 05 | 01/06 / E03 E04 | R08 R10 / AT-S01-06 | AT05_NullArchiveIdentity, AT05_NullObservation, AT03_AT05_AT06_ControlledEnvelopeSurface; compiler exhaustive/nonnull |
| 06 | 02–06 / E01 E02 E03 E05 | R01 R04 R06 R08 R10 / AT-S01-02/05/06/07/10 | AT06_RepeatPureComposition, shared surface; later static review |

## Fixed independent fixtures
Archive G1 01234567-89ab-7cde-8fab-0123456789ab, G2 01234567-89ab-7cde-8fab-0123456789ac. Sources A/B use frozen C01 AccountA/B literals, exact ordinal folder " folder-A ", UIDVALIDITY 7u, UID 42u. Typed C01 prerequisites, never manufactured invalid objects. Compare primitive values and complete ordered octets, not SUT equality or derived expected digest. Input attachment is exact ASCII CRLF literal in acceptance tests, one final CRLF, 504 bytes, base64 attachment AP9BDQqAAEINCn8=; no parsing. Binary and BinaryVariant use unchanged C01 fixtures; expected bytes fixed separately. Initialized Empty distinct from default.
| Fixture | Length | SHA-256 independent KAT |
|---|---:|---|
| Attachment | 504 | 6d953494165a61944303d39a12bffd6451da25a0a3fceb76572641ec65ed732c |
| Binary | 11 | 2178ffed0b389debc89484d6ff3ab2b136e935e3a82c667b2bee18ee66171e96 |
| BinaryVariant | 11 | 02639a22d2b30f175fa1420aeee4e52f7675da0b8b7704ba3c2b0edc1727efe2 |
| Empty | 0 | e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855 |

## Expected RED and independent structural evidence
Eight behavioral cases (six composition/snapshot/repeat and two distinct null PRE) must fail directly at ArchiveEnvelope.Create with NotImplementedException marker RED: ArchiveEnvelope.Create and actual first SUT frame. Tests assert actual required Created or exact PRE, never stub failure as success. One structural metadata-only PASS. Reflection only exact public PRE call, unwrap original SUT exception; no bypass construction. No C01 dependency RED, no skip, infra error or missing oracle. Expected native exit 2 with 154 C01 GREEN and 1 C02 structural PASS; actual discovery/TRX authoritative. Downstream assertions not reached in RED. Positive exhaustive external consumer and eight exact negative compiler probes (CS8509 twice, CS8625 twice, CS1729 once, CS0200 three) outside tracked candidate. No blanket repetition of unchanged C01 compiler qualification. Freeze C02 tests and trace; no alterations during Development.

## GREEN source review obligations and limits
Both nonnull PRE before hashing, exact ArgumentNullException and parameter; no precedence for both null. Private sealed non-record envelope, three getter-only members, one factory and native two-arm union. Reuse valid C01 observation, exact C01-B on full Observation.OriginalBytes; forward existing Failed object, no new catch/fallback/default/null/partial result. No revalidation, normalization, redundant copy, arbitrary digest, new ID/lookup/merge, I/O, persistence, status or verification/rehydration shortcut. Native caller-fabricated default outside operation not impossible; not a legal return. No envelope reference equality or persistent idempotency claim. Repeated inputs and unchanged values are finite evidence, not universal purity. C01-B CryptographicException forwarding reviewed statically if no natural supported reproducible failure; no mock/seam/injection. Unexpected failure or new recoverable condition requires disposition. C02 cannot establish source authenticity/canonicality/continuity, acquisition completeness, MIME correctness, persistent uniqueness, trusted stored references, durability, recovery or archival success. Creation is not verification of stored bytes by replacing the expected digest. No S01 scenario discharged. All prior C01 limits retained, F02 prevention not audit.
