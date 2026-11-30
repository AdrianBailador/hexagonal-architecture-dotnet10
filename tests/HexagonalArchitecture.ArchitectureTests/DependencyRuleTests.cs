using System.Reflection;
using HexagonalArchitecture.Adapters.Infrastructure;
using HexagonalArchitecture.Adapters.Persistence;
using HexagonalArchitecture.Core.Domain;
using Xunit;

namespace HexagonalArchitecture.ArchitectureTests;

public class DependencyRuleTests
{
    private static readonly Assembly CoreAssembly = typeof(Booking).Assembly;
    private static readonly Assembly PersistenceAssembly = typeof(EfBookingRepository).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(SystemClock).Assembly;

    private static IEnumerable<string> ReferencedAssemblyNames(Assembly assembly) =>
        assembly.GetReferencedAssemblies().Select(a => a.Name ?? string.Empty);

    [Fact]
    public void Core_does_not_reference_any_Entity_Framework_package()
    {
        Assert.DoesNotContain(
            ReferencedAssemblyNames(CoreAssembly),
            name => name.StartsWith("Microsoft.EntityFrameworkCore"));
    }

    [Fact]
    public void Core_does_not_reference_AspNetCore()
    {
        Assert.DoesNotContain(
            ReferencedAssemblyNames(CoreAssembly),
            name => name.StartsWith("Microsoft.AspNetCore"));
    }

    [Fact]
    public void Core_does_not_reference_the_persistence_adapter()
    {
        Assert.DoesNotContain(ReferencedAssemblyNames(CoreAssembly), name => name == PersistenceAssembly.GetName().Name);
    }

    [Fact]
    public void Core_does_not_reference_the_infrastructure_adapter()
    {
        Assert.DoesNotContain(ReferencedAssemblyNames(CoreAssembly), name => name == InfrastructureAssembly.GetName().Name);
    }

    [Fact]
    public void Persistence_adapter_does_not_reference_AspNetCore()
    {
        Assert.DoesNotContain(
            ReferencedAssemblyNames(PersistenceAssembly),
            name => name.StartsWith("Microsoft.AspNetCore"));
    }

    [Fact]
    public void Infrastructure_adapter_does_not_reference_Entity_Framework()
    {
        Assert.DoesNotContain(
            ReferencedAssemblyNames(InfrastructureAssembly),
            name => name.StartsWith("Microsoft.EntityFrameworkCore"));
    }
}
