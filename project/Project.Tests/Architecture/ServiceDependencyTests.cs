using Project.DAL.Data;
using Project.Logic.Services;
using Xunit;

namespace Project.Tests.Architecture
{
    public class ServiceDependencyTests
    {
        private static IEnumerable<Type> ApplicationServices() =>
            typeof(CarApplicationService).Assembly
                .GetTypes()
                .Where(type => type.IsPublic && type.Name.EndsWith("ApplicationService"));

        [Fact]
        public void ApplicationServices_ShouldBeDiscovered()
        {
            Assert.Equal(5, ApplicationServices().Count());
        }

        [Fact]
        public void ApplicationServices_ShouldDependOnlyOnApplicationDbContext()
        {
            foreach (Type service in ApplicationServices())
            {
                var constructor = Assert.Single(service.GetConstructors());
                var parameter = Assert.Single(constructor.GetParameters());

                Assert.Equal(typeof(ApplicationDbContext), parameter.ParameterType);
            }
        }
    }
}
