using System.Collections.Immutable;
using System.Reflection;
using System.Runtime.ExceptionServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static HaMi.MailArchive.Tests.MessageIdentityFixtures;

namespace HaMi.MailArchive.Tests;

[TestClass]
public sealed class ArchiveEnvelopeContractTests
{
    private static MethodInfo Factory()
    {
        var method = typeof(ArchiveEnvelope).GetMethod("Create", BindingFlags.Public | BindingFlags.Static, null,
            new[] { typeof(ArchiveIdentity), typeof(SourceObservation) }, null)
            ?? throw new AssertFailedException("Missing exact envelope factory.");
        Assert.AreEqual(typeof(CreateArchiveEnvelopeResult), method.ReturnType);
        return method;
    }

    [TestMethod]
    public void AT03_AT05_AT06_ControlledEnvelopeSurface()
    {
        var type = typeof(ArchiveEnvelope);
        Assert.IsTrue(type.IsClass && type.IsSealed);
        Assert.AreEqual(typeof(object), type.BaseType);
        Assert.AreEqual(0, type.GetConstructors(BindingFlags.Public | BindingFlags.Instance).Length);
        var constructors = type.GetConstructors(BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.HasCount(1, constructors);
        Assert.IsTrue(constructors[0].IsPrivate);
        CollectionAssert.AreEqual(new[] { typeof(ArchiveIdentity), typeof(SourceObservation), typeof(ContentIdentity) },
            constructors[0].GetParameters().Select(p => p.ParameterType).ToArray());
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);
        var expected = new[] { ("ArchiveIdentity", typeof(ArchiveIdentity)), ("Observation", typeof(SourceObservation)),
            ("ContentIdentity", typeof(ContentIdentity)) };
        CollectionAssert.AreEquivalent(expected.Select(p => p.Item1).ToArray(), properties.Select(p => p.Name).ToArray());
        var context = new NullabilityInfoContext();
        foreach (var (name, valueType) in expected)
        {
            var property = type.GetProperty(name) ?? throw new AssertFailedException($"Missing {name}.");
            Assert.AreEqual(valueType, property.PropertyType);
            Assert.IsFalse(property.CanWrite);
            Assert.IsNotNull(property.GetMethod);
            Assert.IsFalse(property.GetMethod.IsStatic);
            Assert.AreEqual(NullabilityState.NotNull, context.Create(property).ReadState);
        }
        Assert.HasCount(0, type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static));
        Assert.HasCount(0, type.GetEvents(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static));
        Assert.HasCount(0, type.GetNestedTypes(BindingFlags.Public));
        CollectionAssert.AreEqual(new[] { "Create" }, type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Select(m => m.Name).ToArray());
        Assert.IsTrue(type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .All(m => m.IsSpecialName && m.Name.StartsWith("get_", StringComparison.Ordinal)));
        var parameters = Factory().GetParameters();
        CollectionAssert.AreEqual(new[] { "archiveIdentity", "observation" }, parameters.Select(p => p.Name).ToArray());
        foreach (var parameter in parameters)
            Assert.AreEqual(NullabilityState.NotNull, context.Create(parameter).ReadState);
    }

    private static void InvokeInvalid(params object?[] arguments)
    {
        try
        {
            Factory().Invoke(null, arguments);
        }
        catch (TargetInvocationException wrapped)
        {
            var inner = wrapped.InnerException ?? throw new AssertFailedException("No inner SUT exception.");
            ExceptionDispatchInfo.Capture(inner).Throw();
        }
    }

    private static void ExpectNullPre(string name, Action action)
    {
        try
        {
            action();
        }
        catch (ArgumentNullException error)
        {
            Assert.AreEqual(typeof(ArgumentNullException), error.GetType());
            Assert.AreEqual(name, error.ParamName);
            return;
        }
        throw new AssertFailedException("Expected typed null PRE exception; call returned.");
    }

    [TestMethod]
    public void AT05_NullArchiveIdentity()
    {
        var source = SourceIdentity.Create(AccountA, " folder-A ", 7u, 42u) switch
        {
            SourceIdentity value => value,
            InvalidIdentity => throw new AssertFailedException("Invalid source prerequisite."),
            Failed => throw new AssertFailedException("Failed source prerequisite.")
        };
        var observation = SourceObservation.Create(source, Binary);
        ExpectNullPre("archiveIdentity", () => InvokeInvalid(null, observation));
    }

    [TestMethod]
    public void AT05_NullObservation()
    {
        var archive = ArchiveIdentity.Create(new Guid("01234567-89ab-7cde-8fab-0123456789ab")) switch
        {
            ArchiveIdentity value => value,
            InvalidIdentity => throw new AssertFailedException("Invalid archive prerequisite."),
            Failed => throw new AssertFailedException("Failed archive prerequisite.")
        };
        ExpectNullPre("observation", () => InvokeInvalid(archive, null));
    }
}
