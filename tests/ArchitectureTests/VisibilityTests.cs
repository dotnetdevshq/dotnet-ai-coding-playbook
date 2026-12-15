using System.Reflection;
using Playbook.Infrastructure;

namespace Playbook.ArchitectureTests;

/// <summary>
/// Enforces the visibility rules from src/Infrastructure/AGENTS.md and src/Api/AGENTS.md.
/// A type that is public can be used from anywhere, so these tests keep the public surface as small as the rules say.
/// </summary>
public sealed class VisibilityTests
{
    private const string EntityFrameworkMigration = "Microsoft.EntityFrameworkCore.Migrations.Migration";

    private static readonly Assembly InfrastructureAssembly = typeof(InfrastructureServiceRegistration).Assembly;
    private static readonly Assembly ApiAssembly = typeof(Program).Assembly;

    [Fact]
    public void InfrastructureExposesOnlyItsServiceRegistration()
    {
        // The DbContext, the configurations and the repositories stay internal, so no other layer can query the database.
        // Migrations are left out: the EF Core tools generate them as public classes, and they hold no code that others call.
        string[] violations = InfrastructureAssembly.GetExportedTypes()
            .Where(type => type != typeof(InfrastructureServiceRegistration) && !IsMigration(type))
            .Select(type => type.FullName ?? type.Name)
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.True(
            violations.Length == 0,
            $"Make these Infrastructure types internal: {string.Join(", ", violations)}");
    }

    [Fact]
    public void ApiExposesNoTypesExceptProgram()
    {
        // Endpoint classes and request types are internal. Program stays public so integration tests can start the API.
        string[] violations = ApiAssembly.GetExportedTypes()
            .Where(type => type != typeof(Program))
            .Select(type => type.FullName ?? type.Name)
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.True(
            violations.Length == 0,
            $"Make these Api types internal: {string.Join(", ", violations)}");
    }

    private static bool IsMigration(Type type)
    {
        for (Type? current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (current.FullName == EntityFrameworkMigration)
            {
                return true;
            }
        }

        return false;
    }
}
