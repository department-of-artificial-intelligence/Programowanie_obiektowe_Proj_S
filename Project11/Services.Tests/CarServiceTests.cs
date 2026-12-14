using DAL;
using Microsoft.EntityFrameworkCore;
using Model;
using Project1.Model;
using Services.DTO.Branch;
using Services.DTO.Car;
using Services.Services;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Services.Tests
{
    public class CarServiceTests
    {
        private AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateAvailableCar()
        {
            await using var context = CreateContext();
            var branchService = new BranchService(context);
            var carService = new CarService(context);

            var branch = await branchService.CreateAsync(new CreateBranchDto
            {
                Name = "Main",
                Address = "Street 1",
                City = "Kyiv",
                PhoneNumber = "123456",
                OpeningHours = "08:00-20:00"
            });

            var car = await carService.CreateAsync(new CreateCarDto
            {
                Model = "BMW M3",
                EnginePower = 480,
                PricePerHour = 350m,
                BranchId = branch.Id
            });

            Assert.Equal("BMW M3", car.Model);
            Assert.Equal(CarStatus.Available, car.Status);
        }

        [Fact]
        public async Task GetAvailableCarsAsync_ShouldReturnOnlyAvailableCars()
        {
            await using var context = CreateContext();
            var branchService = new BranchService(context);
            var carService = new CarService(context);

            var branch = await branchService.CreateAsync(new CreateBranchDto
            {
                Name = "Main",
                Address = "Street 1",
                City = "Kyiv",
                PhoneNumber = "123456",
                OpeningHours = "08:00-20:00"
            });

            await carService.CreateAsync(new CreateCarDto
            {
                Model = "Audi A4",
                EnginePower = 200,
                PricePerHour = 150m,
                BranchId = branch.Id
            });

            var available = await carService.GetAvailableCarsAsync();

            Assert.Single(available);
        }
    }
}