using System.Collections.Immutable;

namespace HaMi.MailArchive;

public sealed class SourceObservation
{
    private SourceObservation(SourceIdentity source, ImmutableArray<byte> originalBytes)
    {
        Source = source;
        OriginalBytes = originalBytes;
    }

    public SourceIdentity Source { get; }
    public ImmutableArray<byte> OriginalBytes { get; }

    public static SourceObservation Create(SourceIdentity source, ImmutableArray<byte> originalBytes)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (originalBytes.IsDefault)
            throw new ArgumentException("Original bytes must be initialized.", nameof(originalBytes));

        return new SourceObservation(source, originalBytes);
    }
}
