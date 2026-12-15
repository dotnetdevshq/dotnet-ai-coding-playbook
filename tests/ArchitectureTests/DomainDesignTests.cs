using System.Reflection;
using System.Runtime.CompilerServices;
using Playbook.Domain.Todos;

namespace Playbook.ArchitectureTests;

/// <summary>
/// Enforces design rules from src/Domain/AGENTS.md that the compiler cannot check by itself.
/// </summary>
public sealed class DomainDesignTests
{
    private const string InitOnlyMarker = "System.Runtime.CompilerServices.IsExternalInit";

    private static readonly Assembly DomainAssembly = typeof(TodoItem).Assembly;

    [Fact]
    public void DomainTypesHaveNoPublicSetters()
    {
        // A public setter lets any caller change state without going through the rules of the entity.
        // Init-only properties are allowed, because they cannot change after the object is created.
        string[] violations = DomainAssembly.GetExportedTypes()
            .SelectMany(type => type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(property => property.SetMethod is { IsPublic: true } setter && !IsInitOnly(setter))
            .Select(property => $"{property.DeclaringType?.Name}.{property.Name}")
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.True(
            violations.Length == 0,
            $"Domain properties must not have a public setter: {string.Join(", ", violations)}");
    }

    [Fact]
    public void DomainUsesDateTimeOffsetForPointsInTime()
    {
        // A DateTime does not say which time zone it is in. DateTimeOffset does.
        string[] violations = AllDomainTypes()
            .SelectMany(type => MembersUsingType(type, IsDateTime))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.True(
            violations.Length == 0,
            $"Domain code must use DateTimeOffset, not DateTime: {string.Join(", ", violations)}");
    }

    [Fact]
    public void DomainHasNoAsyncCode()
    {
        // Domain code is plain, synchronous, in-memory code. Anything that needs to wait belongs in another layer.
        string[] violations = AllDomainTypes()
            .SelectMany(type => MembersUsingType(type, IsTaskType))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.True(
            violations.Length == 0,
            $"Domain code must not use Task or ValueTask: {string.Join(", ", violations)}");
    }

    [Fact]
    public void DomainClassesHaveNoPublicConstructors()
    {
        // Entities are created through a named factory method, so the creation rules live in one place.
        // Records are left out, because a positional record has a public constructor by design.
        string[] violations = DomainAssembly.GetExportedTypes()
            .Where(type => type.IsClass && !type.IsAbstract && !IsRecord(type))
            .Where(type => type.GetConstructors(BindingFlags.Public | BindingFlags.Instance).Length > 0)
            .Select(type => type.Name)
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.True(
            violations.Length == 0,
            $"Domain classes must keep their constructors private and use a factory method: {string.Join(", ", violations)}");
    }

    private static bool IsInitOnly(MethodInfo setter)
    {
        return setter.ReturnParameter
            .GetRequiredCustomModifiers()
            .Any(modifier => modifier.FullName == InitOnlyMarker);
    }

    private static IEnumerable<Type> AllDomainTypes()
    {
        // Compiler-generated types (lambdas, iterators) are left out. Their members repeat what the source already declares.
        return DomainAssembly.GetTypes()
            .Where(type => !type.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false));
    }

    private static IEnumerable<string> MembersUsingType(Type type, Func<Type, bool> matches)
    {
        const BindingFlags AllDeclared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

        IEnumerable<string> properties = type.GetProperties(AllDeclared)
            .Where(property => matches(property.PropertyType))
            .Select(property => $"{type.Name}.{property.Name}");

        IEnumerable<string> fields = type.GetFields(AllDeclared)
            .Where(field => !field.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false) && matches(field.FieldType))
            .Select(field => $"{type.Name}.{field.Name}");

        IEnumerable<string> methods = type.GetMethods(AllDeclared)
            .Where(method => !method.IsSpecialName)
            .Where(method => matches(method.ReturnType) || method.GetParameters().Any(parameter => matches(parameter.ParameterType)))
            .Select(method => $"{type.Name}.{method.Name}");

        IEnumerable<string> constructors = type.GetConstructors(AllDeclared)
            .Where(constructor => constructor.GetParameters().Any(parameter => matches(parameter.ParameterType)))
            .Select(constructor => $"{type.Name} constructor");

        return properties.Concat(fields).Concat(methods).Concat(constructors).Distinct();
    }

    private static bool IsDateTime(Type type)
    {
        return (Nullable.GetUnderlyingType(type) ?? type) == typeof(DateTime);
    }

    private static bool IsTaskType(Type type)
    {
        Type definition = type.IsGenericType ? type.GetGenericTypeDefinition() : type;

        return definition == typeof(Task) || definition == typeof(Task<>)
            || definition == typeof(ValueTask) || definition == typeof(ValueTask<>);
    }

    private static bool IsRecord(Type type)
    {
        // The compiler gives every record a hidden clone method. There is no public API that says "record".
        return type.GetMethod("<Clone>$", BindingFlags.Public | BindingFlags.Instance) is not null;
    }
}
