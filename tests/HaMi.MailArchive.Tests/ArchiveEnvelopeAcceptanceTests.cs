using System.Collections.Immutable;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static HaMi.MailArchive.Tests.MessageIdentityFixtures;

namespace HaMi.MailArchive.Tests;

[TestClass]
public sealed class ArchiveEnvelopeAcceptanceTests
{
    private static readonly Guid G1 = new("01234567-89ab-7cde-8fab-0123456789ab");
    private static readonly Guid G2 = new("01234567-89ab-7cde-8fab-0123456789ac");
    private const string Folder = " folder-A ";
    private const uint Validity = 7u;
    private const uint Uid = 42u;
    private const string AttachmentText =
        "Date: Mon, 14 Dec 2026 12:00:00 +0000\r\n" +
        "From: a@example.invalid\r\n" +
        "To: b@example.invalid\r\n" +
        "Subject: C02 attachment fixture\r\n" +
        "MIME-Version: 1.0\r\n" +
        "Content-Type: multipart/mixed; boundary=\"c02-boundary\"\r\n" +
        "\r\n" +
        "--c02-boundary\r\n" +
        "Content-Type: text/plain; charset=us-ascii\r\n" +
        "Content-Transfer-Encoding: 7bit\r\n" +
        "\r\n" +
        "Body A\r\n" +
        "--c02-boundary\r\n" +
        "Content-Type: application/octet-stream; name=\"sample.bin\"\r\n" +
        "Content-Disposition: attachment; filename=\"sample.bin\"\r\n" +
        "Content-Transfer-Encoding: base64\r\n" +
        "\r\n" +
        "AP9BDQqAAEINCn8=\r\n" +
        "--c02-boundary--\r\n";
    private const string AttachmentDigest = "6d953494165a61944303d39a12bffd6451da25a0a3fceb76572641ec65ed732c";
    private const string BinaryDigest = "2178ffed0b389debc89484d6ff3ab2b136e935e3a82c667b2bee18ee66171e96";
    private const string VariantDigest = "02639a22d2b30f175fa1420aeee4e52f7675da0b8b7704ba3c2b0edc1727efe2";
    private const string EmptyDigest = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855";

    private static ArchiveIdentity Archive(Guid id) => ArchiveIdentity.Create(id) switch
    {
        ArchiveIdentity value => value,
        InvalidIdentity => throw new AssertFailedException("Invalid archive prerequisite."),
        Failed => throw new AssertFailedException("Failed archive prerequisite.")
    };

    private static SourceIdentity Source(Guid account) => SourceIdentity.Create(account, Folder, Validity, Uid) switch
    {
        SourceIdentity value => value,
        InvalidIdentity => throw new AssertFailedException("Invalid source prerequisite."),
        Failed => throw new AssertFailedException("Failed source prerequisite.")
    };

    private static ArchiveEnvelope Created(CreateArchiveEnvelopeResult result) => result switch
    {
        ArchiveEnvelope envelope => envelope,
        Failed => throw new AssertFailedException("Expected Created, not Failed.")
    };

    private static void ExactObservation(SourceObservation observation, Guid account, byte[] expected)
    {
        Assert.IsNotNull(observation);
        Assert.IsNotNull(observation.Source);
        Assert.AreEqual(account, observation.Source.AccountIdentity);
        Assert.IsTrue(string.Equals(Folder, observation.Source.FolderIdentity, StringComparison.Ordinal));
        Assert.AreEqual(Validity, observation.Source.UidValidity);
        Assert.AreEqual(Uid, observation.Source.Uid);
        Assert.IsFalse(observation.OriginalBytes.IsDefault);
        Assert.AreEqual(expected.Length, observation.OriginalBytes.Length);
        CollectionAssert.AreEqual(expected, observation.OriginalBytes.ToArray());
    }

    private static void ExactEnvelope(ArchiveEnvelope envelope, Guid id, Guid account, byte[] expected, string digest)
    {
        Assert.IsNotNull(envelope);
        Assert.IsNotNull(envelope.ArchiveIdentity);
        Assert.AreEqual(id, envelope.ArchiveIdentity.Value);
        ExactObservation(envelope.Observation, account, expected);
        Assert.IsNotNull(envelope.ContentIdentity);
        Assert.IsFalse(envelope.ContentIdentity.Value.IsDefault);
        Assert.AreEqual(32, envelope.ContentIdentity.Value.Length);
        CollectionAssert.AreEqual(Convert.FromHexString(digest), envelope.ContentIdentity.Value.ToArray());
    }

    [TestMethod]
    public void AT01_AttachmentComposition()
    {
        var expected = Encoding.ASCII.GetBytes(AttachmentText);
        Assert.AreEqual(504, expected.Length);
        var archive = Archive(G1);
        var observation = SourceObservation.Create(Source(AccountA), ImmutableArray.CreateRange(Encoding.ASCII.GetBytes(AttachmentText)));
        var envelope = Created(ArchiveEnvelope.Create(archive, observation));
        ExactEnvelope(envelope, G1, AccountA, expected, AttachmentDigest);
        Assert.AreEqual(G1, archive.Value);
        ExactObservation(observation, AccountA, expected);
    }

    [TestMethod]
    public void AT02_EqualBytesDistinctIdentities()
    {
        var expected = Convert.FromHexString("00FF410D0A8000420D0A7F");
        var archiveA = Archive(G1);
        var archiveB = Archive(G2);
        var a = SourceObservation.Create(Source(AccountA), Binary);
        var b = SourceObservation.Create(Source(AccountB), Binary);
        var first = Created(ArchiveEnvelope.Create(archiveA, a));
        ExactEnvelope(first, G1, AccountA, expected, BinaryDigest);
        var second = Created(ArchiveEnvelope.Create(archiveB, b));
        ExactEnvelope(second, G2, AccountB, expected, BinaryDigest);
        ExactEnvelope(first, G1, AccountA, expected, BinaryDigest);
        Assert.AreEqual(G1, archiveA.Value);
        Assert.AreEqual(G2, archiveB.Value);
        ExactObservation(a, AccountA, expected);
        ExactObservation(b, AccountB, expected);
    }

    [TestMethod]
    public void AT02_AT04_SameSourceDifferentBytes()
    {
        var expected = Convert.FromHexString("00FF410D0A8000420D0A7F");
        var variant = Convert.FromHexString("00FF410D0A8000430D0A7F");
        var archive = Archive(G1);
        var source = Source(AccountA);
        var a = SourceObservation.Create(source, Binary);
        var b = SourceObservation.Create(source, BinaryVariant);
        var first = Created(ArchiveEnvelope.Create(archive, a));
        ExactEnvelope(first, G1, AccountA, expected, BinaryDigest);
        var second = Created(ArchiveEnvelope.Create(archive, b));
        ExactEnvelope(second, G1, AccountA, variant, VariantDigest);
        ExactEnvelope(first, G1, AccountA, expected, BinaryDigest);
        Assert.AreEqual(G1, archive.Value);
        ExactObservation(a, AccountA, expected);
        ExactObservation(b, AccountA, variant);
    }

    [TestMethod]
    public void AT03_SnapshotAndExportIsolation()
    {
        var expected = Convert.FromHexString("00FF410D0A8000420D0A7F");
        var buffer = Convert.FromHexString("00FF410D0A8000420D0A7F");
        var archive = Archive(G1);
        var observation = SourceObservation.Create(Source(AccountA), ImmutableArray.CreateRange(buffer));
        buffer[0] = 0x55;
        var envelope = Created(ArchiveEnvelope.Create(archive, observation));
        ExactEnvelope(envelope, G1, AccountA, expected, BinaryDigest);
        buffer[7] = 0x99;
        var exported = envelope.Observation.OriginalBytes.ToArray();
        exported[10] = 0x33;
        ExactEnvelope(envelope, G1, AccountA, expected, BinaryDigest);
        ExactObservation(observation, AccountA, expected);
        Assert.AreEqual(G1, archive.Value);
    }

    [TestMethod]
    public void AT04_InitializedEmpty()
    {
        var archive = Archive(G1);
        var observation = SourceObservation.Create(Source(AccountA), ImmutableArray<byte>.Empty);
        var envelope = Created(ArchiveEnvelope.Create(archive, observation));
        ExactEnvelope(envelope, G1, AccountA, Array.Empty<byte>(), EmptyDigest);
        ExactObservation(observation, AccountA, Array.Empty<byte>());
        Assert.AreEqual(G1, archive.Value);
    }

    [TestMethod]
    public void AT06_RepeatPureComposition()
    {
        var expected = Convert.FromHexString("00FF410D0A8000420D0A7F");
        var archive = Archive(G1);
        var observation = SourceObservation.Create(Source(AccountA), Binary);
        var first = Created(ArchiveEnvelope.Create(archive, observation));
        ExactEnvelope(first, G1, AccountA, expected, BinaryDigest);
        var second = Created(ArchiveEnvelope.Create(archive, observation));
        ExactEnvelope(second, G1, AccountA, expected, BinaryDigest);
        ExactEnvelope(first, G1, AccountA, expected, BinaryDigest);
        Assert.AreEqual(G1, archive.Value);
        ExactObservation(observation, AccountA, expected);
    }
}
