# C01 V0.1 Revision 2 – independent RED baseline (#8)

Authority: [C01 original](https://github.com/Snahdul/HaMi-MailArchive/issues/4#issuecomment-7695905519),
[closed result sets](https://github.com/Snahdul/HaMi-MailArchive/issues/4#issuecomment-7695924985),
[accepted Rev2 / D05–D08](https://github.com/Snahdul/HaMi-MailArchive/issues/4#issuecomment-7697052509),
[TD01–TD07 original](https://github.com/Snahdul/HaMi-MailArchive/issues/8#issuecomment-7696162237),
[TD01–TD07 Rev2](https://github.com/Snahdul/HaMi-MailArchive/issues/8#issuecomment-7697179965),
[P01–P04](https://github.com/Snahdul/HaMi-MailArchive/issues/8#issuecomment-7697270337),
[Owner acceptance](https://github.com/Snahdul/HaMi-MailArchive/issues/8#issuecomment-7697317307).
Base 861c3878d53a08b8533e415dd6cd4ad6bfb187ad, Tree d10cf62ba53dadd7d87ceaba8c4853a19f26ae6e.
D01–D08 and original C01-B/C remain binding. No production behavior.

## Independent trace

Method prefixes below refer to MessageIdentityAcceptanceTests (A) or MessageIdentityContractTests (C). All rows under a prefix are part of the oracle. Structural and external compiler checks complement, not replace, executable behavior.

| AT-C01 | Test methods / expected oracle | S01 trace |
|---|---|---|
| 01 | A.AT01_* exact Guid literals, all nonempty versions, case-value equality/hash (AT01_ArchiveRawHexCaseEquivalence: both literal D-format cases directly parsed, independent numeric Guid, equality/hash in both orders), Guid.Empty and malformed/absent D-format rejected with only ArchiveIdentity field. C.ControlledNondefaultImmutableApi (AT01 prefix); external construction/mutation probes. | R01 / AT-S01-01 |
| 02 | A.AT02_* native 1/max, each zero/blank/empty/empty Guid invalid, both raw UID positions independently invalid (absence, syntax, Unicode digits, ignored suffix, sign, range), valid signed/leading-zero representations, complete ordered mixed/all-invalid results, raw/Create equality; AT02_AT03_RawAccountHexCaseEquivalence: both literal D-format cases directly parsed, independent numeric Guid and unchanged tuple. C controlled API. | R01 R02 / AT-S01-01 |
| 03 | A.AT03_* distinct tuple components, ordinal full folder/case/space/Unicode/NUL, nonempty account Guid and parsed/native equality/hash; AT02_AT03_RawAccountHexCaseEquivalence also verifies raw/raw equality and hash consistency in both orders. C controlled API. | R01 R02 / AT-S01-03 |
| 04 | A.AT04_IndependentKnownAnswer: literal SHA-256 empty, abc, binary/CRLF and one-octet variant, exact 32 octets and unchanged evidence, repeat. | R01 R04 R05 / AT-S01-01 |
| 05 | A.AT05_* default distinct from initialized wrong lengths, octet equality/hash over independent arrays, changed octet unequal, caller snapshot and exported copy mutation isolation; C controlled API. | R01 R03 R04 |
| 06 | A.AT06_SameSourceSameBytes: A/X and independent A/X, exact EquivalentSourceMessage, sources and bytes unchanged. | R01 R06 / AT-S01-02 |
| 07 | A.AT07_DistinctSourcesNotMerged: vary account/folder/UIDVALIDITY/UID individually, each with equal and different original bytes, exact DistinctSource, unchanged. | R01 R02 / AT-S01-03 |
| 08 | A.AT08_SameSourceDifferentOctets: beginning/middle/end, after NUL and unequal length, exact IdentityConflict, unchanged. | R01 R03 R08 / AT-S01-04 |
| 09 | A.AT09_* complete synthetic EML missing or repeated Message-ID, equal/different bytes and sources, fixed expected classification, no MIME parsing prerequisite. | R01 R02 / AT-S01-03 |
| 10 | C.AT10_AT11_ExactByteClassifierAndClosedPayloadSurface, A.AT08/09 shared oracles; after Development review actual exact length/octet predicate and absence of shortcuts. | R01 R04 R06 / AT-S01-02/04 |
| 11 | A.AT01/02/05 invalid candidate vs PRE; A.AT04 Empty and A.AT11_* valid empty observations/snapshot; C.AT11_* default evidence and null boundary exceptions, exact inner exception and parameter name for single null, both-null no precedence; C structural tests and external compiler probes; review supported faults per P04. | R08 R10 / AT-S01-10 |
| 12 | A.AT12_* three independent observations reflexive/symmetric/transitive, repeat/reverse distinct/conflict, unchanged bytes and tuples. | R01 R06 |

## Evidence and limits

PRE/POST/INV are the accepted C01 Rev2 and T01 Rev2, not new requirements. A raw nullable input is a normal candidate; typed non-null PRE violations are programming errors. A default digest is invalid; default B/C evidence is a PRE violation; initialized empty evidence is valid. Invalid fields are exact, unique and ordered; failed results do not carry identity/classification. Non-null by design and exact ordinal/native/octet equality. Tests assert valid/invalid/classification or PRE outcomes, never NotImplementedException as success. All behavior entrypoints intentionally throw with operation marker; downstream tests are dependency RED at the first legitimate unimplemented factory. Both-null C checks no precedence; single-null C checks require one legitimately constructed observation. Reflection only invokes the accepted nonnullable methods with deliberate null arguments and unwraps SUT errors; no forged instances.
No artificial collision, fault seam, cancellation or persistence. B recoverable CryptographicException mapping reviewed after production if no natural supported fault; no naturally identified recoverable A/C faults. Compiler probes use a positive external consumer then exact negative diagnostics, not blanket failing compilation. External logs, scripts, fixture hashes and actual result identities remain outside tracked candidate. Tests and fixtures must remain frozen through Development after acceptance.

Independent fixture bytes are literal hex or explicit ASCII/CRLF strings in MessageIdentityFixtures.cs, not parser/SUT output; KAT constants from independent Python hashlib and contractual values. Compare actual octets, not ImmutableArray identity; no concrete hashcode expected. Finite tests, NRT, and public surface checks do not prove universal invariants, absence of hidden mutation, correct predicates or failure mapping. Review all production paths. No proof of archive Guid uniqueness, canonical source/provenance, acquisition completeness, trusted reference, storage integrity/recovery, persistence, or S01 acceptance.
