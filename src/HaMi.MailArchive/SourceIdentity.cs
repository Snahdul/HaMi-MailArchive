using System.Collections.Immutable;

namespace HaMi.MailArchive;

public sealed class SourceIdentity : IEquatable<SourceIdentity>
{
    private SourceIdentity(Guid accountIdentity, string folderIdentity, uint uidValidity, uint uid)
    {
        AccountIdentity = accountIdentity;
        FolderIdentity = folderIdentity;
        UidValidity = uidValidity;
        Uid = uid;
    }

    public Guid AccountIdentity { get; }
    public string FolderIdentity { get; }
    public uint UidValidity { get; }
    public uint Uid { get; }

    public static SourceIdentityResult Create(Guid accountIdentity, string folderIdentity, uint uidValidity, uint uid)
    {
        ArgumentNullException.ThrowIfNull(folderIdentity);

        var fields = InvalidFields(accountIdentity != Guid.Empty, !string.IsNullOrWhiteSpace(folderIdentity),
            uidValidity != 0, uid != 0);
        if (!fields.IsEmpty)
            return new InvalidIdentity(fields);

        return new SourceIdentity(accountIdentity, folderIdentity, uidValidity, uid);
    }

    public static SourceIdentityResult Parse(string? accountIdentity, string? folderIdentity, string? uidValidity, string? uid)
    {
        var accountValid = ArchiveIdentity.TryParseNonEmptyGuid(accountIdentity.AsSpan(), out var account);
        var validityValid = TryParseUid(uidValidity.AsSpan(), out var validity);
        var uidValid = TryParseUid(uid.AsSpan(), out var number);
        var fields = InvalidFields(accountValid, !string.IsNullOrWhiteSpace(folderIdentity), validityValid, uidValid);

        if (folderIdentity is not null && fields.IsEmpty)
            return new SourceIdentity(account, folderIdentity, validity, number);

        return new InvalidIdentity(fields);
    }

    private static ImmutableArray<IdentityField> InvalidFields(bool accountValid, bool folderValid, bool validityValid, bool uidValid)
    {
        var fields = ImmutableArray.CreateBuilder<IdentityField>();
        if (!accountValid)
            fields.Add(IdentityField.AccountIdentity);
        if (!folderValid)
            fields.Add(IdentityField.FolderIdentity);
        if (!validityValid)
            fields.Add(IdentityField.UidValidity);
        if (!uidValid)
            fields.Add(IdentityField.Uid);

        return fields.ToImmutable();
    }

    private static bool TryParseUid(ReadOnlySpan<char> candidate, out uint value)
    {
        value = 0;
        if (candidate.IsEmpty)
            return false;

        if (candidate[0] == '+')
            candidate = candidate[1..];

        // Negative values and all non-ASCII digits are outside the accepted range/grammar.
        if (candidate.IsEmpty)
            return false;

        uint parsed = 0;
        foreach (var character in candidate)
        {
            if (!char.IsAsciiDigit(character))
                return false;

            var digit = (uint)(character - '0');
            if (parsed > (uint.MaxValue - digit) / 10)
                return false;

            parsed = parsed * 10 + digit;
        }

        value = parsed;
        return value != 0;
    }

    public bool Equals(SourceIdentity? other) =>
        other is not null &&
        AccountIdentity == other.AccountIdentity &&
        string.Equals(FolderIdentity, other.FolderIdentity, StringComparison.Ordinal) &&
        UidValidity == other.UidValidity &&
        Uid == other.Uid;

    public override bool Equals(object? obj) => obj is SourceIdentity other && Equals(other);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(AccountIdentity);
        hash.Add(FolderIdentity, StringComparer.Ordinal);
        hash.Add(UidValidity);
        hash.Add(Uid);
        return hash.ToHashCode();
    }
}
