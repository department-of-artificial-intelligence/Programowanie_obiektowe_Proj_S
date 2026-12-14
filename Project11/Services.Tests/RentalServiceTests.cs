using DAL;
using Microsoft.EntityFrameworkCore;
using Model;
using Project1.Model;
using Services.DTO.Branch;
using Services.DTO.Car;
using Services.DTO.Customer;
using Services.DTO.Rental;
using Services.Services;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Services.Tests
{
    public class RentalServiceTests
    {
        private AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        private async Task<(int carId, int customerId)> SeedCarAndCustomerAsync(AppDbContext context, decimal pricePerHour = 200m)
        {
            var branchService = new BranchService(context);
            var carService = new CarService(context);
            var customerService = new CustomerService(context);

            var branch = await branchService.CreateAsync(new CreateBranchDto
            {
                Name = "Central",
                Address = "Main St 1",
                City = "Kyiv",
                PhoneNumber = "+380501112233",
                OpeningHours = "08:00-20:00"
            });

            var car = await carService.CreateAsync(new CreateCarDto
            {
                Model = "Toyota Camry",
                EnginePower = 205,
                PricePerHour = pricePerHour,
                BranchId = branch.Id
            });

            var customer = await customerService.CreateAsync(new CreateCustomerDto
            {
                FirstName = "Olena",
                LastName = "Koval",
                PhoneNumber = "+380931112233",
                Email = "olena@gmail.com",
                DriverLicense = "ABC123456"
            });

            return (car.Id, customer.Id);
        }

        [Fact]
        public async Task CreateRental_ShouldChangeCarStatusToRented()
        {
            await using var context = CreateContext();
            var (carId, customerId) = await SeedCarAndCustomerAsync(context);

            var rentalService = new RentalService(context);
            var carService = new CarService(context);

            await rentalService.CreateAsync(new CreateRentalDto
            {
                CarId = carId,
                CustomerId = customerId,
                StartDate = DateTime.Now
            });

            var car = await carService.GetByIdAsync(carId);
            Assert.Equal(CarStatus.Rented, car?.Status);
        }

        [Fact]
        public async Task CreateRental_WhenCarAlreadyRented_ShouldThrowException()
        {
            await using var context = CreateContext();
            var (carId, customerId) = await SeedCarAndCustomerAsync(context);

            var rentalService = new RentalService(context);

            await rentalService.CreateAsync(new CreateRentalDto
            {
                CarId = carId,
                CustomerId = customerId,
                StartDate = DateTime.Now
            });

            await Assert.ThrowsAnyAsync<Exception>(() =>
                rentalService.CreateAsync(new CreateRentalDto
                {
                    CarId = carId,
                    CustomerId = customerId,
                    StartDate = DateTime.Now
                }));
        }

        [Fact]
        public async Task CompleteRental_ShouldCalculateTotalPriceAndFreeCar()
        {
            await using var context = CreateContext();
            var (carId, customerId) = await SeedCarAndCustomerAsync(context, pricePerHour: 200m);

            var rentalService = new RentalService(context);
            var carService = new CarService(context);

            var start = DateTime.Now;
            var rental = await rentalService.CreateAsync(new CreateRentalDto
            {
                CarId = carId,
                CustomerId = customerId,
                StartDate = start
            });

            var completed = await rentalService.CompleteAsync(rental.Id, start.AddHours(3));
            var carAfter = await carService.GetByIdAsync(carId);

            Assert.Equal(600m, completed.TotalPrice);
            Assert.Equal(CarStatus.Available, carAfter?.Status);
        }
    }
}