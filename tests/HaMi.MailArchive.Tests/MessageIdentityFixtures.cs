using System.Collections.Immutable;
using System.Text;

namespace HaMi.MailArchive.Tests;

// Fixed, synthetic input and oracle bytes independent of the product.
internal static class MessageIdentityFixtures
{
    internal const string AccountAText = "11111111-2222-4333-8444-555555555555";
    internal const string AccountBText = "aaaaaaaa-bbbb-7ccc-8ddd-eeeeeeeeeeee";
    internal const string NonstandardGuidText = "00000000-0000-0000-0000-000000000001";
    internal static Guid AccountA => new(AccountAText);
    internal static Guid AccountB => new(AccountBText);
    internal static ImmutableArray<byte> Bytes(string hex) => ImmutableArray.CreateRange(Convert.FromHexString(hex));
    internal static ImmutableArray<byte> X => Bytes("00410D0A");
    internal static ImmutableArray<byte> Y => Bytes("00420D0A");
    internal static ImmutableArray<byte> Binary => Bytes("00FF410D0A8000420D0A7F");
    internal static ImmutableArray<byte> BinaryVariant => Bytes("00FF410D0A8000430D0A7F");
    internal const string MissingIdText = "From: a@example.invalid\r\nTo: b@example.invalid\r\nSubject: Synthetic\r\n\r\nBody A\r\n";
    internal const string RepeatedId1Text = "From: a@example.invalid\r\nTo: b@example.invalid\r\nMessage-ID: <duplicate@example.invalid>\r\nSubject: Synthetic\r\n\r\nBody A\r\n";
    internal const string RepeatedId2Text = "From: a@example.invalid\r\nTo: b@example.invalid\r\nMessage-ID: <duplicate@example.invalid>\r\nSubject: Synthetic\r\n\r\nBody B\r\n";
    internal static ImmutableArray<byte> Eml(string text) => ImmutableArray.CreateRange(Encoding.ASCII.GetBytes(text));
    internal const string DigestLiteral = "000102030405060708090A0B0C0D0E0F101112131415161718191A1B1C1D1E1F";
}
