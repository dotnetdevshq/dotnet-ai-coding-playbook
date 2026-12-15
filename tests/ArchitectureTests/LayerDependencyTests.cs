using System.Reflection;
using Playbook.Application.Todos;
using Playbook.Domain.Todos;
using Playbook.Infrastructure;

namespace Playbook.ArchitectureTests;

/// <summary>
/// Enforces the dependency rule from AGENTS.md: dependencies point inward only.
/// These tests fail the build when a layer starts using something it must not use,
/// whether or not the author read the rules.
/// </summary>
public sealed class LayerDependencyTests
{
    private const string EntityFramework = "Microsoft.EntityFrameworkCore";
    private const string AspNetCore = "Microsoft.AspNetCore";
    private const string DependencyInjectionAbstractions = "Microsoft.Extensions.DependencyInjection.Abstractions";

    private static readonly Assembly DomainAssembly = typeof(TodoItem).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(TodoService).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(InfrastructureServiceRegistration).Assembly;
    private static readonly Assembly ApiAssembly = typeof(Program).Assembly;

    [Fact]
    public void DomainUsesNoOtherLayerAndNoFramework()
    {
        // An allowlist, not a denylist: any package that is not part of .NET itself fails,
        // including packages nobody thought to forbid.
        AssertUsesOnly(DomainAssembly);
    }

    [Fact]
    public void ApplicationDoesNotUseInfrastructureApiOrFrameworks()
    {
        AssertUsesNone(ApplicationAssembly, "Playbook.Infrastructure", "Playbook.Api", EntityFramework, AspNetCore);
    }

    [Fact]
    public void ApplicationUsesOnlyDomainAndDependencyInjectionAbstractions()
    {
        // A new package in the application layer must be added here on purpose, with a reason in the pull request.
        AssertUsesOnly(ApplicationAssembly, "Playbook.Domain", DependencyInjectionAbstractions);
    }

    [Fact]
    public void InfrastructureDoesNotUseApiOrAspNetCore()
    {
        AssertUsesNone(InfrastructureAssembly, "Playbook.Api", AspNetCore);
    }

    [Fact]
    public void ApiDoesNotUseDomain()
    {
        // The API talks to the application layer and returns its DTOs. It never handles entities.
        AssertUsesNone(ApiAssembly, "Playbook.Domain");
    }

    [Fact]
    public void ApiDoesNotUseEntityFramework()
    {
        // The API may reference Infrastructure to register its services, but it must not query the database itself.
        AssertUsesNone(ApiAssembly, EntityFramework);
    }

    private static void AssertUsesOnly(Assembly assembly, params string[] allowedAssemblies)
    {
        // Everything else must be part of .NET itself.
        string[] violations = assembly.GetReferencedAssemblies()
            .Select(reference => reference.Name ?? string.Empty)
            .Where(name => !IsPartOfDotNet(name) && !allowedAssemblies.Contains(name, StringComparer.Ordinal))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.True(
            violations.Length == 0,
            $"{assembly.GetName().Name} must not depend on: {string.Join(", ", violations)}");
    }

    private static bool IsPartOfDotNet(string assemblyName)
    {
        return assemblyName is "System" or "netstandard" or "mscorlib"
            || assemblyName.StartsWith("System.", StringComparison.Ordinal);
    }

    private static void AssertUsesNone(Assembly assembly, params string[] forbiddenPrefixes)
    {
        // The compiler only records references that the code really uses,
        // so this list shows what the layer depends on in practice.
        string[] violations = assembly.GetReferencedAssemblies()
            .Select(reference => reference.Name ?? string.Empty)
            .Where(name => forbiddenPrefixes.Any(prefix => name.StartsWith(prefix, StringComparison.Ordinal)))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.True(
            violations.Length == 0,
            $"{assembly.GetName().Name} must not depend on: {string.Join(", ", violations)}");
    }
}
