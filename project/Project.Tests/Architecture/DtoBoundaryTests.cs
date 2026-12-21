using System.Reflection;
using Project.DTO.Car;
using Project.Logic.Services;
using Xunit;

namespace Project.Tests.Architecture
{
    // Enforce the DTO boundary across the solution:
    //   * DTOs and application services never expose domain types 
    public class DtoBoundaryTests
    {
        private const string ModelNamespace = "Project.Model";

        private static IEnumerable<Type> ApplicationServices() =>
            typeof(CarApplicationService).Assembly
                .GetTypes()
                .Where(t => t.IsPublic && t.Name.EndsWith("ApplicationService"));

        private static IEnumerable<Type> DtoTypes() =>
            typeof(CarDto).Assembly
                .GetTypes()
                .Where(t => t.IsPublic
                    && t.Namespace != null
                    && t.Namespace.StartsWith("Project.DTO")
                    && t.Name.EndsWith("Dto"));

        private static bool IsDomainType(Type type) =>
            type.Namespace != null && type.Namespace.StartsWith(ModelNamespace);

        // Expands Task<List<T>>, T?, T[]... into every type that appears in it.
        private static IEnumerable<Type> Flatten(Type type)
        {
            yield return type;

            if (type.HasElementType)
            {
                foreach (var inner in Flatten(type.GetElementType()!))
                    yield return inner;
            }

            if (type.IsGenericType)
            {
                foreach (var argument in type.GetGenericArguments())
                {
                    foreach (var inner in Flatten(argument))
                        yield return inner;
                }
            }
        }

        [Fact]
        public void ApplicationServices_ShouldBeDiscovered()
        {
            var names = ApplicationServices().Select(t => t.Name).ToList();

            Assert.Contains("UserApplicationService", names);
            Assert.Contains("WalletApplicationService", names);
            Assert.Contains("CarApplicationService", names);
            Assert.Contains("ChargingStationApplicationService", names);
            Assert.Contains("ChargingSessionApplicationService", names);
        }

        [Fact]
        public void ApplicationServices_ShouldNotExposeDomainTypesInPublicMethods()
        {
            var violations = new List<string>();

            foreach (var service in ApplicationServices())
            {
                var methods = service.GetMethods(
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

                foreach (var method in methods)
                {
                    var used = new[] { method.ReturnType }
                        .Concat(method.GetParameters().Select(p => p.ParameterType))
                        .SelectMany(Flatten)
                        .Where(IsDomainType);

                    foreach (var type in used)
                        violations.Add($"{service.Name}.{method.Name} exposes {type.FullName}");
                }
            }

            Assert.Empty(violations);
        }

        [Fact]
        public void Dtos_ShouldNotExposeDomainTypes()
        {
            var violations = new List<string>();

            foreach (var dto in DtoTypes())
            {
                foreach (var property in dto.GetProperties())
                {
                    foreach (var type in Flatten(property.PropertyType).Where(IsDomainType))
                        violations.Add($"{dto.Name}.{property.Name} exposes {type.FullName}");
                }
            }

            Assert.Empty(violations);
        }

        [Fact]
        public void Dtos_ShouldBeDiscovered()
        {
            var names = DtoTypes().Select(t => t.Name).ToList();

            Assert.Contains("CarDto", names);
            Assert.Contains("UserDto", names);
            Assert.Contains("WalletDto", names);
            Assert.Contains("WalletTransactionDto", names);
            Assert.Contains("ChargingStationDto", names);
            Assert.Contains("ChargingSessionDto", names);
            Assert.Contains("CreateUserDto", names);
            Assert.Contains("StartChargingSessionDto", names);
        }
    }
}
