using System.Collections.Immutable;

namespace HaMi.MailArchive;

public sealed class ContentIdentity : IEquatable<ContentIdentity>
{
    private ContentIdentity(ImmutableArray<byte> digest) => Value = digest;

    public ImmutableArray<byte> Value { get; }

    public static ContentIdentityResult Create(ImmutableArray<byte> digest)
    {
        if (digest.IsDefault || digest.Length != 32)
            return new InvalidIdentity(ImmutableArray.Create(IdentityField.ContentIdentity));

        return new ContentIdentity(digest);
    }

    public bool Equals(ContentIdentity? other) =>
        other is not null && Value.AsSpan().SequenceEqual(other.Value.AsSpan());

    public override bool Equals(object? obj) => obj is ContentIdentity other && Equals(other);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var octet in Value)
            hash.Add(octet);

        return hash.ToHashCode();
    }
}
