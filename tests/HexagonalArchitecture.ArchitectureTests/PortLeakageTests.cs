using System.Linq;
using System.Reflection;
using HexagonalArchitecture.Core.Ports.Outbound;
using Xunit;

namespace HexagonalArchitecture.ArchitectureTests;

public class PortLeakageTests
{
    [Fact]
    public void Outbound_ports_do_not_expose_IQueryable()
    {
        var outboundPortsNamespace = typeof(IBookingRepository).Namespace;

        var portInterfaces = typeof(IBookingRepository).Assembly.GetTypes()
            .Where(t => t.IsInterface && t.Namespace == outboundPortsNamespace);

        foreach (var port in portInterfaces)
        {
            foreach (var method in port.GetMethods())
            {
                var typesInSignature = method.GetParameters()
                    .Select(p => p.ParameterType)
                    .Append(method.ReturnType);

                Assert.DoesNotContain(
                    typesInSignature,
                    LeaksIQueryable);
            }
        }
    }

    private static bool LeaksIQueryable(Type type)
    {
        if (type == typeof(IQueryable))
        {
            return true;
        }

        if (type.IsGenericType)
        {
            if (type.GetGenericTypeDefinition() == typeof(IQueryable<>))
            {
                return true;
            }

            return type.GetGenericArguments().Any(LeaksIQueryable);
        }

        return false;
    }
}
