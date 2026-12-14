using DAL;
using Services.DTO.Branch;
using Services.DTO.Car;
using Services.DTO.Customer;
using Services.DTO.Employee;
using Services.DTO.Rental;
using Services.Services;
using System;
using System.Threading.Tasks;

namespace Project1
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            await using var context = new AppDbContext();

            var branchService = new BranchService(context);
            var carService = new CarService(context);
            var customerService = new CustomerService(context);
            var employeeService = new EmployeeService(context);
            var rentalService = new RentalService(context);

            var branch = await branchService.CreateAsync(new CreateBranchDto
            {
                Name = "Central Branch",
                Address = "Main St 10",
                City = "Kyiv",
                PhoneNumber = "+380501112233",
                OpeningHours = "08:00-20:00"
            });

            var employee = await employeeService.CreateAsync(new CreateEmployeeDto
            {
                FirstName = "Ivan",
                LastName = "Petrenko",
                PhoneNumber = "+380671234567",
                Email = "ivan@rental.com",
                Position = "Manager",
                Salary = 25000m,
                HireDate = DateTime.Now,
                BranchId = branch.Id
            });

            var car = await carService.CreateAsync(new CreateCarDto
            {
                Model = "Camry",
                EnginePower = 500,
                PricePerHour = 200m,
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

            var startTime = DateTime.Now;
            var rental = await rentalService.CreateAsync(new CreateRentalDto
            {
                CarId = car.Id,
                CustomerId = customer.Id,
                StartDate = startTime
            });

            var carWhileRented = await carService.GetByIdAsync(car.Id);
            Console.WriteLine($"Статус авто під час оренди: {carWhileRented?.Status}");

            var completedRental = await rentalService.CompleteAsync(rental.Id, startTime.AddHours(3));
            var carAfterReturn = await carService.GetByIdAsync(car.Id);

            Console.WriteLine($"Вартість оренди за 3 год: {completedRental.TotalPrice}");
            Console.WriteLine($"Статус авто після повернення: {carAfterReturn?.Status}");
        }
    }
}