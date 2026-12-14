using System.Collections.Immutable;

namespace HaMi.MailArchive;

public union ArchiveIdentityResult(ArchiveIdentity, InvalidIdentity, Failed);
public union SourceIdentityResult(SourceIdentity, InvalidIdentity, Failed);
public union ContentIdentityResult(ContentIdentity, InvalidIdentity, Failed);
public union DeriveContentIdentityResult(ContentIdentity, Failed);
public union ClassifySourceObservationResult(DistinctSource, EquivalentSourceMessage, IdentityConflict, Failed);

public enum IdentityField { ArchiveIdentity, AccountIdentity, FolderIdentity, UidValidity, Uid, ContentIdentity }
public enum FailureReason { ExecutionFault }

public sealed class InvalidIdentity
{
    internal InvalidIdentity(ImmutableArray<IdentityField> fields) => Fields = fields;
    public ImmutableArray<IdentityField> Fields { get; }
}
public sealed class Failed
{
    internal Failed(FailureReason reason) => Reason = reason;
    public FailureReason Reason { get; }
}
public sealed class DistinctSource;
public sealed class EquivalentSourceMessage;
public sealed class IdentityConflict;
