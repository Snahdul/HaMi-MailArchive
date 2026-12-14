using System.Collections.Immutable;
using System.Reflection;
using System.Runtime.ExceptionServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static HaMi.MailArchive.Tests.MessageIdentityFixtures;

[assembly: DoNotParallelize]

namespace HaMi.MailArchive.Tests;

[TestClass]
public sealed class MessageIdentityContractTests
{
    private static MethodInfo Method(Type owner, string name, Type result, params Type[] parameters)
    {
        var method = owner.GetMethod(name, BindingFlags.Public | BindingFlags.Static, null, parameters, null)
            ?? throw new AssertFailedException($"Missing API {owner.Name}.{name}.");
        Assert.AreEqual(result, method.ReturnType);
        return method;
    }

    private static void Properties(Type type, params (string Name, Type Type)[] expected)
    {
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        CollectionAssert.AreEquivalent(expected.Select(p => p.Name).ToArray(), properties.Select(p => p.Name).ToArray());
        var context = new NullabilityInfoContext();
        foreach (var (name, valueType) in expected)
        {
            var property = type.GetProperty(name) ?? throw new AssertFailedException($"Missing {name}.");
            Assert.AreEqual(valueType, property.PropertyType);
            Assert.IsFalse(property.CanWrite);
            Assert.IsNotNull(property.GetMethod);
            Assert.AreEqual(NullabilityState.NotNull, context.Create(property).ReadState);
        }
    }

    private static void Controlled(Type type)
    {
        Assert.IsTrue(type.IsClass);
        Assert.IsTrue(type.IsSealed);
        Assert.AreEqual(typeof(object), type.BaseType);
        Assert.AreEqual(0, type.GetConstructors(BindingFlags.Public | BindingFlags.Instance).Length);
        var constructors = type.GetConstructors(BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.IsTrue(constructors.Length > 0);
        foreach (var ctor in constructors)
            Assert.IsTrue(ctor.IsPrivate);
        Assert.AreEqual(0, type.GetFields(BindingFlags.Public | BindingFlags.Instance).Length);
        Assert.AreEqual(0, type.GetEvents(BindingFlags.Public | BindingFlags.Instance).Length);
        Assert.AreEqual(0, type.GetNestedTypes(BindingFlags.Public).Length);
    }

    private static void StaticNames(Type type, params string[] expected) =>
        CollectionAssert.AreEquivalent(expected, type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Select(m => m.Name).ToArray());

    [TestMethod]
    public void AT01_AT02_AT03_AT05_AT11_ControlledNondefaultImmutableApi()
    {
        Controlled(typeof(ArchiveIdentity));
        Controlled(typeof(SourceIdentity));
        Controlled(typeof(ContentIdentity));
        Controlled(typeof(SourceObservation));
        Assert.IsTrue(typeof(IEquatable<ArchiveIdentity>).IsAssignableFrom(typeof(ArchiveIdentity)));
        Assert.IsTrue(typeof(IEquatable<SourceIdentity>).IsAssignableFrom(typeof(SourceIdentity)));
        Assert.IsTrue(typeof(IEquatable<ContentIdentity>).IsAssignableFrom(typeof(ContentIdentity)));
        Properties(typeof(ArchiveIdentity), ("Value", typeof(Guid)));
        Properties(typeof(SourceIdentity), ("AccountIdentity", typeof(Guid)), ("FolderIdentity", typeof(string)),
            ("UidValidity", typeof(uint)), ("Uid", typeof(uint)));
        Properties(typeof(ContentIdentity), ("Value", typeof(ImmutableArray<byte>)));
        Properties(typeof(SourceObservation), ("Source", typeof(SourceIdentity)), ("OriginalBytes", typeof(ImmutableArray<byte>)));
        StaticNames(typeof(ArchiveIdentity), "Create", "Parse");
        StaticNames(typeof(SourceIdentity), "Create", "Parse");
        StaticNames(typeof(ContentIdentity), "Create");
        StaticNames(typeof(SourceObservation), "Create");
        var context = new NullabilityInfoContext();
        var folder = Method(typeof(SourceIdentity), "Create", typeof(SourceIdentityResult), typeof(Guid), typeof(string), typeof(uint), typeof(uint));
        Assert.AreEqual(NullabilityState.NotNull, context.Create(folder.GetParameters()[1]).ReadState);
        var rawArchive = Method(typeof(ArchiveIdentity), "Parse", typeof(ArchiveIdentityResult), typeof(string));
        Assert.AreEqual(NullabilityState.Nullable, context.Create(rawArchive.GetParameters()[0]).ReadState);
        var rawSource = Method(typeof(SourceIdentity), "Parse", typeof(SourceIdentityResult), typeof(string), typeof(string), typeof(string), typeof(string));
        foreach (var parameter in rawSource.GetParameters())
            Assert.AreEqual(NullabilityState.Nullable, context.Create(parameter).ReadState);
        Method(typeof(ArchiveIdentity), "Create", typeof(ArchiveIdentityResult), typeof(Guid));
        Method(typeof(ContentIdentity), "Create", typeof(ContentIdentityResult), typeof(ImmutableArray<byte>));
        var observation = Method(typeof(SourceObservation), "Create", typeof(SourceObservation), typeof(SourceIdentity), typeof(ImmutableArray<byte>));
        Assert.AreEqual(NullabilityState.NotNull, context.Create(observation.GetParameters()[0]).ReadState);
        Assert.AreEqual(NullabilityState.NotNull, context.Create(observation.ReturnParameter).ReadState);
    }

    [TestMethod]
    public void AT10_AT11_ExactByteClassifierAndClosedPayloadSurface()
    {
        StaticNames(typeof(MessageIdentity), "DeriveContentIdentity", "ClassifySourceObservation");
        Method(typeof(MessageIdentity), "DeriveContentIdentity", typeof(DeriveContentIdentityResult), typeof(ImmutableArray<byte>));
        var classify = Method(typeof(MessageIdentity), "ClassifySourceObservation", typeof(ClassifySourceObservationResult), typeof(SourceObservation), typeof(SourceObservation));
        var context = new NullabilityInfoContext();
        foreach (var parameter in classify.GetParameters())
            Assert.AreEqual(NullabilityState.NotNull, context.Create(parameter).ReadState);
        Properties(typeof(InvalidIdentity), ("Fields", typeof(ImmutableArray<IdentityField>)));
        Properties(typeof(Failed), ("Reason", typeof(FailureReason)));
        foreach (var type in new[] { typeof(InvalidIdentity), typeof(Failed) })
        {
            Assert.IsTrue(type.IsSealed);
            Assert.AreEqual(0, type.GetConstructors().Length);
            Assert.AreEqual(0, type.GetFields(BindingFlags.Public | BindingFlags.Instance).Length);
        }
        foreach (var type in new[] { typeof(DistinctSource), typeof(EquivalentSourceMessage), typeof(IdentityConflict) })
        {
            Assert.IsTrue(type.IsSealed);
            Assert.AreEqual(0, type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Length);
            Assert.AreEqual(0, type.GetFields(BindingFlags.Public | BindingFlags.Instance).Length);
        }
        CollectionAssert.AreEquivalent(new[] { "ArchiveIdentity", "AccountIdentity", "FolderIdentity", "UidValidity", "Uid", "ContentIdentity" }, Enum.GetNames<IdentityField>());
        CollectionAssert.AreEqual(new[] { "ExecutionFault" }, Enum.GetNames<FailureReason>());
    }

    // Only the specifically authorized negative PRE probes deliberately supply null.
    // Unwrap TargetInvocationException so stub failure retains its actual SUT frame.
    private static void InvokeInvalid(MethodInfo method, params object?[] arguments)
    {
        try
        {
            method.Invoke(null, arguments);
        }
        catch (TargetInvocationException wrapped)
        {
            var inner = wrapped.InnerException ?? throw new AssertFailedException("No inner SUT exception.");
            ExceptionDispatchInfo.Capture(inner).Throw();
        }
    }

    private static T Pre<T>(Action action) where T : ArgumentException
    {
        try
        {
            action();
        }
        catch (T error)
        {
            Assert.AreEqual(typeof(T), error.GetType());
            return error;
        }
        throw new AssertFailedException($"Expected PRE exception {typeof(T).Name}; call returned.");
    }

    private static SourceIdentity ValidSource() => SourceIdentity.Create(AccountA, "folder-A", 1, 1) switch
    {
        SourceIdentity value => value,
        InvalidIdentity => throw new AssertFailedException("Expected valid source fixture."),
        Failed => throw new AssertFailedException("Expected valid source fixture, not Failed.")
    };

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void AT11_TypedNullFolderIsPreViolation(bool otherInvalid)
    {
        var method = Method(typeof(SourceIdentity), "Create", typeof(SourceIdentityResult), typeof(Guid), typeof(string), typeof(uint), typeof(uint));
        var error = Pre<ArgumentNullException>(() => InvokeInvalid(method,
            otherInvalid ? Guid.Empty : AccountA, null, otherInvalid ? 0u : 1u, otherInvalid ? 0u : 1u));
        Assert.AreEqual("folderIdentity", error.ParamName);
    }

    [TestMethod]
    public void AT11_DefaultDerivationEvidenceIsPreViolation() =>
        Pre<ArgumentException>(() => MessageIdentity.DeriveContentIdentity(default));

    [TestMethod]
    public void AT11_DefaultObservationEvidenceIsPreViolation()
    {
        var source = ValidSource();
        Pre<ArgumentException>(() => SourceObservation.Create(source, default));
    }

    [TestMethod]
    public void AT11_NullSourceIsPreViolation()
    {
        var method = Method(typeof(SourceObservation), "Create", typeof(SourceObservation), typeof(SourceIdentity), typeof(ImmutableArray<byte>));
        var error = Pre<ArgumentNullException>(() => InvokeInvalid(method, null, X));
        Assert.AreEqual("source", error.ParamName);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void AT11_NullObservationIsPreViolation(bool leftMissing)
    {
        var method = Method(typeof(MessageIdentity), "ClassifySourceObservation", typeof(ClassifySourceObservationResult), typeof(SourceObservation), typeof(SourceObservation));
        var valid = SourceObservation.Create(ValidSource(), X);
        var error = Pre<ArgumentNullException>(() => InvokeInvalid(method, leftMissing ? null : valid, leftMissing ? valid : null));
        Assert.AreEqual(leftMissing ? "left" : "right", error.ParamName);
    }

    [TestMethod]
    public void AT11_BothNullObservationsNoClassification()
    {
        var method = Method(typeof(MessageIdentity), "ClassifySourceObservation", typeof(ClassifySourceObservationResult), typeof(SourceObservation), typeof(SourceObservation));
        var error = Pre<ArgumentNullException>(() => InvokeInvalid(method, null, null));
        // No precedence requirement between the two simultaneous PRE violations.
        Assert.IsTrue(error.ParamName is "left" or "right");
    }
}
