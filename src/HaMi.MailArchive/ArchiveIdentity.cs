using System.Collections.Immutable;

namespace HaMi.MailArchive;

public sealed class ArchiveIdentity : IEquatable<ArchiveIdentity>
{
    private ArchiveIdentity(Guid value) => Value = value;

    public Guid Value { get; }

    public static ArchiveIdentityResult Create(Guid value)
    {
        if (value == Guid.Empty)
            return new InvalidIdentity(ImmutableArray.Create(IdentityField.ArchiveIdentity));

        return new ArchiveIdentity(value);
    }

    public static ArchiveIdentityResult Parse(string? candidate)
    {
        if (!TryParseNonEmptyGuid(candidate.AsSpan(), out var value))
            return new InvalidIdentity(ImmutableArray.Create(IdentityField.ArchiveIdentity));

        return new ArchiveIdentity(value);
    }

    // Shared GUID admission grammar for archive and account identities.
    internal static bool TryParseNonEmptyGuid(ReadOnlySpan<char> candidate, out Guid value)
    {
        value = Guid.Empty;
        if (candidate.Length != 36)
            return false;

        for (var i = 0; i < candidate.Length; i++)
        {
            if (i is 8 or 13 or 18 or 23)
            {
                if (candidate[i] != '-')
                    return false;
            }
            else if (!char.IsAsciiHexDigit(candidate[i]))
                return false;
        }

        return Guid.TryParseExact(candidate, "D", out value) && value != Guid.Empty;
    }

    public bool Equals(ArchiveIdentity? other) => other is not null && Value == other.Value;
    public override bool Equals(object? obj) => obj is ArchiveIdentity other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
}
