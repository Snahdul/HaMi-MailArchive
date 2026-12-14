Feature: S01 - Archive an Original Message
  As an archive operator
  I want to preserve complete original email messages with provenance
  So that their integrity and recoverability can be verified

  @AT-S01-01 @R01 @R02 @R03 @R04 @R05 @R08 @R09 @R10
  Scenario: Verified archival and original message retrieval
    Given a complete synthetic original message including an attachment
    And a valid SourceIdentity
    When the original message is archived
    Then archival success is reported only with verified persistence
    And the ArchiveIdentity identifies the archive entry
    And the retrieved original is byte-identical to the supplied original
    And its SourceIdentity is preserved

  @AT-S01-02 @R01 @R03 @R06 @R08 @R10 @Idempotency
  Scenario: Repeated archival of the same source message
    Given a successfully archived source message
    When the same SourceIdentity and original bytes are submitted again
    Then the original ArchiveIdentity is retained
    And no additional logical archive entry exists
    And the preserved original is unchanged
    And success is reported only if its verification conditions are satisfied

  @AT-S01-03 @R01 @R02 @Identity @Provenance
  Scenario: Identical content from distinct sources
    Given two original messages with identical bytes
    And distinct SourceIdentities
    When both messages are successfully archived
    Then their ArchiveIdentities are distinct
    And both SourceIdentities are preserved
    And both retrieved originals match the supplied bytes

  @AT-S01-04 @R01 @R03 @R08 @R10 @Immutability
  Scenario: Conflicting content for an existing source
    Given a successfully archived source message
    When different original bytes are submitted with the same SourceIdentity
    Then an IdentityConflict is reported
    And the archived original and provenance remain unchanged
    And no additional logical archive entry is created

  @AT-S01-05 @R04 @R08 @R10 @Integrity
  Scenario: Detection of corrupted original bytes
    Given a successfully archived original message
    And its persisted original bytes have been corrupted
    When integrity verification is performed
    Then an integrity violation is reported
    And the corrupted original is not reported as verified

  @AT-S01-06 @R07 @R08 @R10 @FailSafeProcessing
  Scenario: Known persistence failure
    Given a complete original message and a valid SourceIdentity
    And a controlled failure that prevents required durable persistence
    When the message is archived
    Then the known failure is reported
    And no unverified archive entry is reported as successfully archived

  @AT-S01-07 @R08 @R10 @Reconciliation
  Scenario: Unknown persistence outcome
    Given an archival attempt with an unresolved persistence outcome
    When the archival result is determined
    Then the outcome is reported as unknown
    And neither success nor a known rollback is asserted
    And reconciliation is required before a verified success claim

  @AT-S01-08 @R07 @R09 @Recoverability
  Scenario: Recovery within the defined failure boundary
    Given a successfully archived original message and its provenance
    And a failure within the approved recovery contract
    When the archive is recovered
    Then the original bytes match the independent original fixture
    And the original ArchiveIdentity and SourceIdentity are preserved
    And integrity verification succeeds
