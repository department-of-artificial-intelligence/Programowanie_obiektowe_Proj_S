using Microsoft.EntityFrameworkCore;
using Project.DAL.Data;

namespace Project.Tests.Helpers
{
    public static class TestDatabase
    {
        public static ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }
    }
}
