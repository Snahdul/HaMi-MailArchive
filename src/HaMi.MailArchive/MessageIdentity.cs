using System.Collections.Immutable;
using System.Security.Cryptography;

namespace HaMi.MailArchive;

public static class MessageIdentity
{
    public static DeriveContentIdentityResult DeriveContentIdentity(ImmutableArray<byte> originalBytes)
    {
        if (originalBytes.IsDefault)
            throw new ArgumentException("Original bytes must be initialized.", nameof(originalBytes));

        byte[] digest;
        try
        {
            digest = SHA256.HashData(originalBytes.AsSpan());
        }
        catch (CryptographicException)
        {
            return new Failed(FailureReason.ExecutionFault);
        }

        return ContentIdentity.Create(ImmutableArray.CreateRange(digest)) switch
        {
            ContentIdentity identity => identity,
            InvalidIdentity => throw new InvalidOperationException("SHA-256 returned an invalid digest shape."),
            Failed failure => failure
        };
    }

    public static ClassifySourceObservationResult ClassifySourceObservation(SourceObservation left, SourceObservation right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (!left.Source.Equals(right.Source))
            return new DistinctSource();

        if (left.OriginalBytes.AsSpan().SequenceEqual(right.OriginalBytes.AsSpan()))
            return new EquivalentSourceMessage();

        return new IdentityConflict();
    }
}
