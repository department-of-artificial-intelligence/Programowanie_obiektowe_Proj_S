using Microsoft.EntityFrameworkCore;
using Project.DAL.Data;
using Xunit;

namespace Project.Tests.Data
{
    public class ApplicationDbContextTests
    {
        [Fact]
        public void CanCreateDatabaseModel()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("ModelValidationTest")
                .Options;

            using var context = new ApplicationDbContext(options);

            var entityTypes = context.Model.GetEntityTypes()
                .Select(entity => entity.ClrType)
                .ToList();

            Assert.Contains(typeof(Project.Model.Entities.User), entityTypes);
            Assert.Contains(typeof(Project.Model.Entities.Wallet), entityTypes);
            Assert.Contains(typeof(Project.Model.Entities.WalletTransaction), entityTypes);
            Assert.Contains(typeof(Project.Model.Entities.Car), entityTypes);
            Assert.Contains(typeof(Project.Model.Entities.ChargingStation), entityTypes);
            Assert.Contains(typeof(Project.Model.Entities.ChargingSession), entityTypes);
        }

        [Fact]
        public void DbSetProperties_ShouldHavePublicGetterAndSetter()
        {
            var dbSetProperties = typeof(ApplicationDbContext)
                .GetProperties()
                .Where(property => property.PropertyType.IsGenericType
                    && property.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>))
                .ToList();

            Assert.Equal(6, dbSetProperties.Count);

            Assert.All(dbSetProperties, property =>
            {
                Assert.True(property.GetMethod?.IsPublic);
                Assert.True(property.SetMethod?.IsPublic);
            });
        }
    }
}
