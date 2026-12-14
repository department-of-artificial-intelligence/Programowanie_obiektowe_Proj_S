using DAL;
using Microsoft.EntityFrameworkCore;
using Services.DTO.Branch;
using Services.Services;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Services.Tests
{
    public class BranchServiceTests
    {
        private AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task CreateAndGetAll_ShouldSaveAndReturnBranches()
        {
            await using var context = CreateContext();
            var service = new BranchService(context);

            var created = await service.CreateAsync(new CreateBranchDto
            {
                Name = "Central",
                Address = "Main St 1",
                City = "Kyiv",
                PhoneNumber = "+380501112233",
                OpeningHours = "08:00-20:00"
            });

            var all = await service.GetAllAsync();

            Assert.Single(all);
            Assert.Equal("Central", created.Name);
        }

        [Fact]
        public async Task DeleteAsync_ShouldRemoveBranch()
        {
            await using var context = CreateContext();
            var service = new BranchService(context);

            var created = await service.CreateAsync(new CreateBranchDto
            {
                Name = "North",
                Address = "North St 5",
                City = "Lviv",
                PhoneNumber = "+380671112233",
                OpeningHours = "09:00-19:00"
            });

            await service.DeleteAsync(created.Id);
            var all = await service.GetAllAsync();

            Assert.Empty(all);
        }
    }
}