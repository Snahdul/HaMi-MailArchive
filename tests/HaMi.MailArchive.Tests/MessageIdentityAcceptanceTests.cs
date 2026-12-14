using System.Collections.Immutable;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static HaMi.MailArchive.Tests.MessageIdentityFixtures;

namespace HaMi.MailArchive.Tests;

[TestClass]
public sealed class MessageIdentityAcceptanceTests
{
    private static ArchiveIdentity Valid(ArchiveIdentityResult result) => result switch
    {
        ArchiveIdentity value => value,
        InvalidIdentity => throw new AssertFailedException("Expected valid archive identity; invalid returned."),
        Failed => throw new AssertFailedException("Expected valid archive identity; Failed returned.")
    };
    private static SourceIdentity Valid(SourceIdentityResult result) => result switch
    {
        SourceIdentity value => value,
        InvalidIdentity => throw new AssertFailedException("Expected valid source identity; invalid returned."),
        Failed => throw new AssertFailedException("Expected valid source identity; Failed returned.")
    };
    private static ContentIdentity Valid(ContentIdentityResult result) => result switch
    {
        ContentIdentity value => value,
        InvalidIdentity => throw new AssertFailedException("Expected valid content identity; invalid returned."),
        Failed => throw new AssertFailedException("Expected valid content identity; Failed returned.")
    };
    private static ContentIdentity Derived(DeriveContentIdentityResult result) => result switch
    {
        ContentIdentity value => value,
        Failed => throw new AssertFailedException("Expected derived content identity; Failed returned.")
    };
    private static InvalidIdentity Invalid(ArchiveIdentityResult result) => result switch
    {
        ArchiveIdentity => throw new AssertFailedException("Invalid archive candidate accepted."),
        InvalidIdentity error => error,
        Failed => throw new AssertFailedException("Expected invalid archive candidate; Failed returned.")
    };
    private static InvalidIdentity Invalid(SourceIdentityResult result) => result switch
    {
        SourceIdentity => throw new AssertFailedException("Invalid source candidate accepted."),
        InvalidIdentity error => error,
        Failed => throw new AssertFailedException("Expected invalid source candidate; Failed returned.")
    };
    private static InvalidIdentity Invalid(ContentIdentityResult result) => result switch
    {
        ContentIdentity => throw new AssertFailedException("Invalid digest accepted."),
        InvalidIdentity error => error,
        Failed => throw new AssertFailedException("Expected invalid digest; Failed returned.")
    };
    private static void Fields(InvalidIdentity error, params IdentityField[] expected)
    {
        Assert.IsNotNull(error);
        Assert.IsFalse(error.Fields.IsDefault);
        CollectionAssert.AreEqual(expected, error.Fields.ToArray());
    }
    private static void Octets(ImmutableArray<byte> expected, ImmutableArray<byte> actual)
    {
        Assert.IsFalse(actual.IsDefault);
        CollectionAssert.AreEqual(expected.ToArray(), actual.ToArray());
    }
    private static void SourceValue(SourceIdentity value, Guid account, string folder, uint validity, uint uid)
    {
        Assert.IsNotNull(value);
        Assert.AreEqual(account, value.AccountIdentity);
        Assert.IsTrue(string.Equals(folder, value.FolderIdentity, StringComparison.Ordinal));
        Assert.AreEqual(validity, value.UidValidity);
        Assert.AreEqual(uid, value.Uid);
    }

    [TestMethod]
    [DataRow(AccountAText)]
    [DataRow(AccountBText)]
    [DataRow(NonstandardGuidText)]
    public void AT01_ArchiveTypedAndRawValid(string candidate)
    {
        var expected = new Guid(candidate);
        var typed = Valid(ArchiveIdentity.Create(expected));
        var parsed = Valid(ArchiveIdentity.Parse(candidate.ToUpperInvariant()));
        Assert.IsNotNull(typed);
        Assert.IsNotNull(parsed);
        Assert.AreEqual(expected, typed.Value);
        Assert.AreEqual(expected, parsed.Value);
        Assert.AreEqual(typed, parsed);
        Assert.IsTrue(typed.Equals(parsed));
        Assert.IsTrue(typed.Equals((object)parsed));
        Assert.AreEqual(typed.GetHashCode(), parsed.GetHashCode());
        Assert.IsFalse(typed.Equals((ArchiveIdentity?)null));
        Assert.IsFalse(typed.Equals((object?)null));
        var different = Valid(ArchiveIdentity.Create(expected == AccountA ? AccountB : AccountA));
        Assert.AreNotEqual(typed, different);
    }

    [TestMethod]
    [DataRow("1234abcd-efab-7cde-8fab-cdefabcdefab", "1234ABCD-EFAB-7CDE-8FAB-CDEFABCDEFAB")]
    [DataRow("1234ABCD-EFAB-7CDE-8FAB-CDEFABCDEFAB", "1234abcd-efab-7cde-8fab-cdefabcdefab")]
    public void AT01_ArchiveRawHexCaseEquivalence(string first, string second)
    {
        var expected = new Guid(0x1234abcd, unchecked((short)0xefab), 0x7cde,
            0x8f, 0xab, 0xcd, 0xef, 0xab, 0xcd, 0xef, 0xab);
        var a = Valid(ArchiveIdentity.Parse(first));
        Assert.IsNotNull(a);
        Assert.AreEqual(expected, a.Value);
        var b = Valid(ArchiveIdentity.Parse(second));
        Assert.IsNotNull(b);
        Assert.AreEqual(expected, b.Value);
        Assert.AreEqual(a, b);
        Assert.IsTrue(a.Equals(b));
        Assert.IsTrue(b.Equals(a));
        Assert.IsTrue(a.Equals((object)b));
        Assert.IsTrue(b.Equals((object)a));
        Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
    }

    [TestMethod]
    public void AT01_ArchiveTypedEmptyRejected() =>
        Fields(Invalid(ArchiveIdentity.Create(Guid.Empty)), IdentityField.ArchiveIdentity);

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" \t")]
    [DataRow("acct-A")]
    [DataRow("00000000-0000-0000-0000-000000000000")]
    [DataRow("11111111222243338444555555555555")]
    [DataRow("{11111111-2222-4333-8444-555555555555}")]
    [DataRow("(11111111-2222-4333-8444-555555555555)")]
    [DataRow("{0x11111111,0x2222,0x4333,{0x84,0x44,0x55,0x55,0x55,0x55,0x55,0x55}}")]
    [DataRow(" 11111111-2222-4333-8444-555555555555")]
    [DataRow("11111111-2222-4333-8444-555555555555 ")]
    [DataRow("11111111-2222-4333-8444-555555555555\0")]
    [DataRow("11111111-2222-4333-8444-55555555555g")]
    public void AT01_ArchiveRawInvalid(string? candidate) =>
        Fields(Invalid(ArchiveIdentity.Parse(candidate)), IdentityField.ArchiveIdentity);

    [TestMethod]
    [DataRow(1u, 1u)]
    [DataRow(uint.MaxValue, 1u)]
    [DataRow(1u, uint.MaxValue)]
    [DataRow(uint.MaxValue, uint.MaxValue)]
    public void AT02_TypedUidBounds(uint validity, uint uid)
    {
        var actual = Valid(SourceIdentity.Create(AccountA, "folder-A", validity, uid));
        SourceValue(actual, AccountA, "folder-A", validity, uid);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    public void AT02_TypedEachInvalidField(int index)
    {
        var result = SourceIdentity.Create(index == 0 ? Guid.Empty : AccountA,
            index == 1 ? " \t" : "folder-A", index == 2 ? 0u : 1u, index == 3 ? 0u : 1u);
        Fields(Invalid(result), new[] { IdentityField.AccountIdentity, IdentityField.FolderIdentity, IdentityField.UidValidity, IdentityField.Uid }[index]);
    }

    [TestMethod]
    public void AT02_TypedAllInvalid() => Fields(
        Invalid(SourceIdentity.Create(Guid.Empty, "", 0, 0)),
        IdentityField.AccountIdentity, IdentityField.FolderIdentity, IdentityField.UidValidity, IdentityField.Uid);

    [TestMethod]
    [DataRow(0, null)]
    [DataRow(0, "")]
    [DataRow(0, " \t")]
    [DataRow(0, "acct-A")]
    [DataRow(0, "00000000-0000-0000-0000-000000000000")]
    [DataRow(0, "11111111222243338444555555555555")]
    [DataRow(0, "{11111111-2222-4333-8444-555555555555}")]
    [DataRow(0, "(11111111-2222-4333-8444-555555555555)")]
    [DataRow(0, "{0x11111111,0x2222,0x4333,{0x84,0x44,0x55,0x55,0x55,0x55,0x55,0x55}}")]
    [DataRow(0, " 11111111-2222-4333-8444-555555555555")]
    [DataRow(0, "11111111-2222-4333-8444-555555555555 ")]
    [DataRow(0, "11111111-2222-4333-8444-555555555555\0")]
    [DataRow(0, "11111111-2222-4333-8444-55555555555g")]
    [DataRow(1, null)]
    [DataRow(1, "")]
    [DataRow(1, "\t\r\n\u2003")]
    public void AT02_RawAccountOrFolderInvalid(int index, string? candidate)
    {
        Fields(Invalid(SourceIdentity.Parse(index == 0 ? candidate : AccountAText,
            index == 1 ? candidate : "folder-A", "1", "1")),
            index == 0 ? IdentityField.AccountIdentity : IdentityField.FolderIdentity);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow(" 1")]
    [DataRow("1 ")]
    [DataRow("0")]
    [DataRow("-0")]
    [DataRow("+0")]
    [DataRow("-1")]
    [DataRow("+")]
    [DataRow("-")]
    [DataRow("4294967296")]
    [DataRow("9999999999999999999999999999999999999999999")]
    [DataRow("1e2")]
    [DataRow("1,000")]
    [DataRow("1_000")]
    [DataRow("١")]
    [DataRow("１")]
    [DataRow("1\0")]
    [DataRow("1x")]
    [DataRow("++1")]
    public void AT02_RawUidValidityInvalid(string? candidate) =>
        Fields(Invalid(SourceIdentity.Parse(AccountAText, "folder-A", candidate, "1")), IdentityField.UidValidity);

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow(" 1")]
    [DataRow("1 ")]
    [DataRow("0")]
    [DataRow("-0")]
    [DataRow("+0")]
    [DataRow("-1")]
    [DataRow("+")]
    [DataRow("-")]
    [DataRow("4294967296")]
    [DataRow("9999999999999999999999999999999999999999999")]
    [DataRow("1e2")]
    [DataRow("1,000")]
    [DataRow("1_000")]
    [DataRow("١")]
    [DataRow("１")]
    [DataRow("1\0")]
    [DataRow("1x")]
    [DataRow("++1")]
    public void AT02_RawUidInvalid(string? candidate) =>
        Fields(Invalid(SourceIdentity.Parse(AccountAText, "folder-A", "1", candidate)), IdentityField.Uid);

    [TestMethod]
    [DataRow("1", 1u)]
    [DataRow("+1", 1u)]
    [DataRow("0000001", 1u)]
    [DataRow("4294967295", uint.MaxValue)]
    [DataRow("+0004294967295", uint.MaxValue)]
    [DataRow("000000000000000000000000000000000000000000000000000000000000000001", 1u)]
    public void AT02_RawValidUidGrammarInBothPositions(string raw, uint expected)
    {
        var validity = Valid(SourceIdentity.Parse(AccountAText, "folder-A", raw, "1"));
        SourceValue(validity, AccountA, "folder-A", expected, 1);
        Assert.AreEqual(Valid(SourceIdentity.Create(AccountA, "folder-A", expected, 1)), validity);
        var uid = Valid(SourceIdentity.Parse(AccountAText, "folder-A", "1", raw));
        SourceValue(uid, AccountA, "folder-A", 1, expected);
        Assert.AreEqual(Valid(SourceIdentity.Create(AccountA, "folder-A", 1, expected)), uid);
    }

    [TestMethod]
    public void AT02_RawAllAbsent() => Fields(
        Invalid(SourceIdentity.Parse(null, null, null, null)),
        IdentityField.AccountIdentity, IdentityField.FolderIdentity, IdentityField.UidValidity, IdentityField.Uid);

    [TestMethod]
    public void AT02_RawMixedAllInvalid() => Fields(
        Invalid(SourceIdentity.Parse("00000000-0000-0000-0000-000000000000", "\t", "4294967296", "x")),
        IdentityField.AccountIdentity, IdentityField.FolderIdentity, IdentityField.UidValidity, IdentityField.Uid);

    [TestMethod]
    public void AT02_RawMixedNonAdjacentInvalid() => Fields(
        Invalid(SourceIdentity.Parse("bad", "folder-A", "1", "-1")),
        IdentityField.AccountIdentity, IdentityField.Uid);

    [TestMethod]
    public void AT02_RawMixedMiddleInvalid() => Fields(
        Invalid(SourceIdentity.Parse(AccountAText, null, "4294967296", "1")),
        IdentityField.FolderIdentity, IdentityField.UidValidity);

    [TestMethod]
    [DataRow("1234abcd-efab-7cde-8fab-cdefabcdefab", "1234ABCD-EFAB-7CDE-8FAB-CDEFABCDEFAB")]
    [DataRow("1234ABCD-EFAB-7CDE-8FAB-CDEFABCDEFAB", "1234abcd-efab-7cde-8fab-cdefabcdefab")]
    public void AT02_AT03_RawAccountHexCaseEquivalence(string first, string second)
    {
        var expected = new Guid(0x1234abcd, unchecked((short)0xefab), 0x7cde,
            0x8f, 0xab, 0xcd, 0xef, 0xab, 0xcd, 0xef, 0xab);
        var a = Valid(SourceIdentity.Parse(first, " folder-A ", "1", "2"));
        SourceValue(a, expected, " folder-A ", 1, 2);
        var b = Valid(SourceIdentity.Parse(second, " folder-A ", "1", "2"));
        SourceValue(b, expected, " folder-A ", 1, 2);
        Assert.AreEqual(a, b);
        Assert.IsTrue(a.Equals(b));
        Assert.IsTrue(b.Equals(a));
        Assert.IsTrue(a.Equals((object)b));
        Assert.IsTrue(b.Equals((object)a));
        Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
    }

    [TestMethod]
    public void AT03_EqualValuesAcrossNativeAndRaw()
    {
        var a = Valid(SourceIdentity.Create(AccountB, " folder-A ", 1, 2));
        var b = Valid(SourceIdentity.Parse(AccountBText.ToUpperInvariant(), " folder-A ", "+01", "002"));
        SourceValue(a, AccountB, " folder-A ", 1, 2);
        SourceValue(b, AccountB, " folder-A ", 1, 2);
        Assert.AreEqual(a, b);
        Assert.IsTrue(a.Equals(b));
        Assert.IsTrue(a.Equals((object)b));
        Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
        Assert.IsFalse(a.Equals((SourceIdentity?)null));
        Assert.IsFalse(a.Equals((object?)null));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    public void AT03_EachComponentIsolates(int component)
    {
        var a = Valid(SourceIdentity.Create(AccountA, "folder-A", 1, 1));
        var b = Valid(SourceIdentity.Create(component == 0 ? AccountB : AccountA,
            component == 1 ? "other/folder-A" : "folder-A",
            component == 2 ? 2u : 1u, component == 3 ? 2u : 1u));
        Assert.AreNotEqual(a, b);
        Assert.IsFalse(a.Equals(b));
    }

    [TestMethod]
    [DataRow("Folder-A", "folder-A")]
    [DataRow(" folder-A", "folder-A")]
    [DataRow("folder-A ", "folder-A")]
    [DataRow("prefix/folder-A", "other/folder-A")]
    [DataRow("caf\u00e9", "cafe\u0301")]
    [DataRow("folder\0-A", "folder-A")]
    public void AT03_FolderOrdinalExact(string left, string right)
    {
        var a = Valid(SourceIdentity.Parse(AccountAText, left, "1", "1"));
        var b = Valid(SourceIdentity.Create(AccountA, right, 1, 1));
        SourceValue(a, AccountA, left, 1, 1);
        SourceValue(b, AccountA, right, 1, 1);
        Assert.AreNotEqual(a, b);
    }

    [TestMethod]
    [DataRow(AccountAText)]
    [DataRow(AccountBText)]
    [DataRow(NonstandardGuidText)]
    public void AT03_AllNonemptyAccountGuidValues(string candidate)
    {
        var expected = new Guid(candidate);
        var typed = Valid(SourceIdentity.Create(expected, "folder-A", 1, 1));
        var parsed = Valid(SourceIdentity.Parse(candidate.ToUpperInvariant(), "folder-A", "1", "1"));
        SourceValue(typed, expected, "folder-A", 1, 1);
        SourceValue(parsed, expected, "folder-A", 1, 1);
        Assert.AreEqual(typed, parsed);
    }

    [TestMethod]
    [DataRow("", "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855")]
    [DataRow("616263", "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad")]
    [DataRow("00FF410D0A8000420D0A7F", "2178ffed0b389debc89484d6ff3ab2b136e935e3a82c667b2bee18ee66171e96")]
    [DataRow("00FF410D0A8000430D0A7F", "02639a22d2b30f175fa1420aeee4e52f7675da0b8b7704ba3c2b0edc1727efe2")]
    public void AT04_IndependentKnownAnswer(string hex, string expectedDigest)
    {
        var bytes = Bytes(hex);
        var actual = Derived(MessageIdentity.DeriveContentIdentity(bytes));
        Assert.IsNotNull(actual);
        Assert.AreEqual(32, actual.Value.Length);
        Octets(Bytes(expectedDigest), actual.Value);
        Octets(Bytes(hex), bytes);
        var repeat = Derived(MessageIdentity.DeriveContentIdentity(Bytes(hex)));
        Octets(Bytes(expectedDigest), repeat.Value);
        Assert.AreEqual(repeat, actual);
        Assert.AreEqual(actual.GetHashCode(), repeat.GetHashCode());
    }

    [TestMethod]
    public void AT05_DefaultDigestInvalid() =>
        Fields(Invalid(ContentIdentity.Create(default)), IdentityField.ContentIdentity);

    [TestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(31)]
    [DataRow(33)]
    public void AT05_InitializedWrongDigestLength(int length) =>
        Fields(Invalid(ContentIdentity.Create(ImmutableArray.CreateRange(new byte[length]))), IdentityField.ContentIdentity);

    [TestMethod]
    public void AT05_OctetEqualityAndImmutableSnapshot()
    {
        var raw = Convert.FromHexString(DigestLiteral);
        var input = ImmutableArray.CreateRange(raw);
        var a = Valid(ContentIdentity.Create(input));
        var b = Valid(ContentIdentity.Create(Bytes(DigestLiteral)));
        Assert.IsNotNull(a);
        Assert.IsNotNull(b);
        Octets(Bytes(DigestLiteral), a.Value);
        Octets(Bytes(DigestLiteral), b.Value);
        Assert.AreEqual(a, b);
        Assert.IsTrue(a.Equals(b));
        Assert.IsTrue(a.Equals((object)b));
        Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
        Assert.IsFalse(a.Equals((ContentIdentity?)null));
        Assert.IsFalse(a.Equals((object?)null));
        raw[0] = 255;
        var export = a.Value.ToArray();
        export[31] = 255;
        Octets(Bytes(DigestLiteral), a.Value);
        Octets(Bytes(DigestLiteral), input);
        Assert.AreEqual(a, b);
        var different = Valid(ContentIdentity.Create(ImmutableArray.CreateRange(raw)));
        Assert.AreNotEqual(a, different);
        Assert.IsFalse(a.Equals(different));
    }

    private static SourceIdentity A()
    {
        var value = Valid(SourceIdentity.Create(AccountA, "folder-A", 1, 1));
        SourceValue(value, AccountA, "folder-A", 1, 1);
        return value;
    }

    private static SourceIdentity ChangedSource(int component)
    {
        var account = component == 0 ? AccountB : AccountA;
        var folder = component == 1 ? "other/folder-A" : "folder-A";
        var validity = component == 2 ? 2u : 1u;
        var uid = component == 3 ? 2u : 1u;
        var value = Valid(SourceIdentity.Create(account, folder, validity, uid));
        SourceValue(value, account, folder, validity, uid);
        return value;
    }

    private enum Relation { Distinct, Equivalent, Conflict }

    private static Relation Actual(ClassifySourceObservationResult result) => result switch
    {
        DistinctSource => Relation.Distinct,
        EquivalentSourceMessage => Relation.Equivalent,
        IdentityConflict => Relation.Conflict,
        Failed => throw new AssertFailedException("Expected successful source classification; Failed returned.")
    };

    private static void Compare(SourceIdentity left, ImmutableArray<byte> leftBytes,
        SourceIdentity right, ImmutableArray<byte> rightBytes, Relation expected)
    {
        // Snapshot the supplied values before invoking SUT; no equality shortcut in the oracle.
        var leftOriginal = ImmutableArray.CreateRange(leftBytes.ToArray());
        var rightOriginal = ImmutableArray.CreateRange(rightBytes.ToArray());
        var leftTuple = (left.AccountIdentity, left.FolderIdentity, left.UidValidity, left.Uid);
        var rightTuple = (right.AccountIdentity, right.FolderIdentity, right.UidValidity, right.Uid);
        var a = SourceObservation.Create(left, leftBytes);
        var b = SourceObservation.Create(right, rightBytes);
        Assert.IsNotNull(a);
        Assert.IsNotNull(b);
        SourceValue(a.Source, leftTuple.Item1, leftTuple.Item2, leftTuple.Item3, leftTuple.Item4);
        SourceValue(b.Source, rightTuple.Item1, rightTuple.Item2, rightTuple.Item3, rightTuple.Item4);
        Octets(leftOriginal, a.OriginalBytes);
        Octets(rightOriginal, b.OriginalBytes);
        Assert.AreEqual(expected, Actual(MessageIdentity.ClassifySourceObservation(a, b)));
        SourceValue(a.Source, leftTuple.Item1, leftTuple.Item2, leftTuple.Item3, leftTuple.Item4);
        SourceValue(b.Source, rightTuple.Item1, rightTuple.Item2, rightTuple.Item3, rightTuple.Item4);
        SourceValue(left, leftTuple.Item1, leftTuple.Item2, leftTuple.Item3, leftTuple.Item4);
        SourceValue(right, rightTuple.Item1, rightTuple.Item2, rightTuple.Item3, rightTuple.Item4);
        Octets(leftOriginal, a.OriginalBytes);
        Octets(rightOriginal, b.OriginalBytes);
        Octets(leftOriginal, leftBytes);
        Octets(rightOriginal, rightBytes);
    }

    [TestMethod]
    public void AT06_SameSourceSameBytes() => Compare(A(), X, A(), X, Relation.Equivalent);

    [TestMethod]
    [DataRow(0, true)]
    [DataRow(0, false)]
    [DataRow(1, true)]
    [DataRow(1, false)]
    [DataRow(2, true)]
    [DataRow(2, false)]
    [DataRow(3, true)]
    [DataRow(3, false)]
    public void AT07_DistinctSourcesNotMerged(int component, bool equalBytes) =>
        Compare(A(), X, ChangedSource(component), equalBytes ? X : Y, Relation.Distinct);

    [TestMethod]
    [DataRow("00420D0A")]
    [DataRow("01410D0A")]
    [DataRow("00410D0B")]
    [DataRow("00410D")]
    [DataRow("00410D0A00")]
    public void AT08_SameSourceDifferentOctets(string other) =>
        Compare(A(), X, A(), Bytes(other), Relation.Conflict);

    [TestMethod]
    [DataRow(MissingIdText)]
    [DataRow(RepeatedId1Text)]
    public void AT09_AbsentOrRepeatedIdSameBytes(string text)
    {
        Compare(A(), Eml(text), A(), Eml(text), Relation.Equivalent);
        Compare(A(), Eml(text), ChangedSource(0), Eml(text), Relation.Distinct);
    }

    [TestMethod]
    public void AT09_DuplicateMessageIdDoesNotOverrideBytesOrSource()
    {
        Compare(A(), Eml(RepeatedId1Text), A(), Eml(RepeatedId2Text), Relation.Conflict);
        Compare(A(), Eml(RepeatedId1Text), ChangedSource(0), Eml(RepeatedId2Text), Relation.Distinct);
        Compare(A(), Eml(MissingIdText), A(), Eml(RepeatedId1Text), Relation.Conflict);
    }

    [TestMethod]
    public void AT11_EmptyEvidenceIsPresent()
    {
        Compare(A(), ImmutableArray<byte>.Empty, A(), ImmutableArray<byte>.Empty, Relation.Equivalent);
        Compare(A(), ImmutableArray<byte>.Empty, A(), X, Relation.Conflict);
        Compare(A(), ImmutableArray<byte>.Empty, ChangedSource(0), ImmutableArray<byte>.Empty, Relation.Distinct);
    }

    [TestMethod]
    public void AT11_ObservationSnapshotPreservesOriginal()
    {
        var raw = Convert.FromHexString("00410D0A");
        var snapshot = ImmutableArray.CreateRange(raw);
        var obs = SourceObservation.Create(A(), snapshot);
        raw[1] = 66;
        var copy = obs.OriginalBytes.ToArray();
        copy[0] = 255;
        Octets(X, obs.OriginalBytes);
        SourceValue(obs.Source, AccountA, "folder-A", 1, 1);
        Assert.AreEqual(Relation.Equivalent, Actual(MessageIdentity.ClassifySourceObservation(obs, SourceObservation.Create(A(), X))));
    }

    [TestMethod]
    public void AT12_EquivalenceLaws()
    {
        var a = SourceObservation.Create(A(), X);
        var b = SourceObservation.Create(A(), X);
        var c = SourceObservation.Create(A(), X);
        foreach (var obs in new[] { a, b, c })
        {
            Assert.AreEqual(Relation.Equivalent, Actual(MessageIdentity.ClassifySourceObservation(obs, obs)));
        }
        foreach (var pair in new[] { (a, b), (b, a), (b, c), (c, b), (a, c), (c, a), (a, b) })
            Assert.AreEqual(Relation.Equivalent, Actual(MessageIdentity.ClassifySourceObservation(pair.Item1, pair.Item2)));
        foreach (var obs in new[] { a, b, c })
        {
            SourceValue(obs.Source, AccountA, "folder-A", 1, 1);
            Octets(X, obs.OriginalBytes);
        }
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void AT12_DistinctAndConflictSymmetricDeterministic(bool distinct)
    {
        var a = SourceObservation.Create(A(), X);
        var b = SourceObservation.Create(distinct ? ChangedSource(0) : A(), Y);
        var expected = distinct ? Relation.Distinct : Relation.Conflict;
        Assert.AreEqual(expected, Actual(MessageIdentity.ClassifySourceObservation(a, b)));
        Assert.AreEqual(expected, Actual(MessageIdentity.ClassifySourceObservation(b, a)));
        Assert.AreEqual(expected, Actual(MessageIdentity.ClassifySourceObservation(a, b)));
        SourceValue(a.Source, AccountA, "folder-A", 1, 1);
        SourceValue(b.Source, distinct ? AccountB : AccountA, "folder-A", 1, 1);
        Octets(X, a.OriginalBytes);
        Octets(Y, b.OriginalBytes);
    }
}
