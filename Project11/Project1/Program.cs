using DAL;
using Microsoft.Extensions.DependencyInjection;
using Services.DTO.Branch;
using Services.DTO.Car;
using Services.DTO.Customer;
using Services.DTO.Employee;
using Services.DTO.Rental;
using Services.Extensions;
using Services.Interfaces;
using Services.Services;
using System;
using System.Text;
using System.Threading.Tasks;

namespace Project1
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var services = new ServiceCollection();

            services.AddDbContext<AppDbContext>();
            services.AddScoped<IBranchService, BranchService>();
            services.AddScoped<ICarService, CarService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IRentalService, RentalService>();

            await using var serviceProvider = services.BuildServiceProvider();
            using var scope = serviceProvider.CreateScope();

            var branchService = scope.ServiceProvider.GetRequiredService<IBranchService>();
            var carService = scope.ServiceProvider.GetRequiredService<ICarService>();
            var customerService = scope.ServiceProvider.GetRequiredService<ICustomerService>();
            var employeeService = scope.ServiceProvider.GetRequiredService<IEmployeeService>();
            var rentalService = scope.ServiceProvider.GetRequiredService<IRentalService>();

            while (true)
            {
                Console.WriteLine("\n=== CAR RENTAL SYSTEM ===");
                Console.WriteLine("1. Branches");
                Console.WriteLine("2. Cars");
                Console.WriteLine("3. Customers");
                Console.WriteLine("4. Employees");
                Console.WriteLine("5. Rentals");
                Console.WriteLine("0. Exit");
                Console.Write("Select a section: ");

                var choice = Console.ReadLine();
                if (choice == "0") break;

                try
                {
                    switch (choice)
                    {
                        case "1":
                            await HandleBranchesMenu(branchService);
                            break;
                        case "2":
                            await HandleCarsMenu(carService);
                            break;
                        case "3":
                            await HandleCustomersMenu(customerService);
                            break;
                        case "4":
                            await HandleEmployeesMenu(employeeService);
                            break;
                        case "5":
                            await HandleRentalsMenu(rentalService);
                            break;
                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        static async Task HandleBranchesMenu(IBranchService branchService)
        {
            Console.WriteLine("\n--- Branches ---");
            Console.WriteLine("1. Show all branches");
            Console.WriteLine("2. Add branch");
            Console.WriteLine("3. Delete branch");
            Console.Write("Action: ");

            switch (Console.ReadLine())
            {
                case "1":
                    var branches = await branchService.GetAllAsync();
                    foreach (var b in branches)
                    {
                        //Console.WriteLine($"ID: {b.Id} | {b.Name} | Address: {b.Address}");
                        b.DisplayInfo();
                    }
                    break;

                case "2":
                    Console.Write("Branch name: ");
                    var name = Console.ReadLine() ?? "";
                    Console.Write("Address: ");
                    var address = Console.ReadLine() ?? "";
                    Console.Write("City: ");
                    var city = Console.ReadLine() ?? "";
                    Console.Write("Phone number: ");
                    var phone = Console.ReadLine() ?? "";
                    Console.Write("Opening Hours: ");
                    var openingHours = Console.ReadLine() ?? "";

                    var created = await branchService.CreateAsync(new CreateBranchDto
                    {
                        Name = name,
                        Address = address,
                        City = city,
                        PhoneNumber = phone,
                        OpeningHours = openingHours
                    });
                    Console.WriteLine($"Branch created with ID: {created.Id}");
                    break;

                case "3":
                    Console.Write("Enter branch ID to delete: ");
                    int id = int.Parse(Console.ReadLine()!);
                    await branchService.DeleteAsync(id);
                    Console.WriteLine("Branch deleted.");
                    break;
            }
        }

        static async Task HandleCarsMenu(ICarService carService)
        {
            Console.WriteLine("\n--- Cars ---");
            Console.WriteLine("1. Show all cars");
            Console.WriteLine("2. Show available cars");
            Console.WriteLine("3. Add car");
            Console.WriteLine("4. Delete car");
            Console.Write("Action: ");

            switch (Console.ReadLine())
            {
                case "1":
                    var allCars = await carService.GetAllAsync();
                    foreach (var c in allCars)
                    {
                        c.DisplayInfo();
                        //Console.WriteLine($"ID: {c.Id} | {c.Model} | Power: {c.EnginePower} | Price/hr: {c.PricePerHour} | Status: {c.Status} | Branch ID: {c.BranchId}");
                    }
                    break;

                case "2":
                    var availableCars = await carService.GetAvailableCarsAsync();
                    foreach (var c in availableCars)
                    {
                        c.DisplayInfo();
                        //Console.WriteLine($"ID: {c.Id} | {c.Model} | Power: {c.EnginePower} | Price/hr: {c.PricePerHour}");
                    }
                    break;

                case "3":
                    Console.Write("Model: ");
                    var model = Console.ReadLine() ?? "";
                    Console.Write("Engine power: ");
                    int enginePower = int.Parse(Console.ReadLine()!);
                    Console.Write("Price per hour: ");
                    decimal price = decimal.Parse(Console.ReadLine()!);
                    Console.Write("Branch ID: ");
                    int branchId = int.Parse(Console.ReadLine()!);

                    var created = await carService.CreateAsync(new CreateCarDto
                    {
                        Model = model,
                        EnginePower = enginePower,
                        PricePerHour = price,
                        BranchId = branchId
                    });
                    Console.WriteLine($"Car added with ID: {created.Id}");
                    break;

                case "4":
                    Console.Write("Enter car ID to delete: ");
                    int id = int.Parse(Console.ReadLine()!);
                    await carService.DeleteAsync(id);
                    Console.WriteLine("Car deleted.");
                    break;
            }
        }

        static async Task HandleCustomersMenu(ICustomerService customerService)
        {
            Console.WriteLine("\n--- Customers ---");
            Console.WriteLine("1. Show all customers");
            Console.WriteLine("2. Add customer");
            Console.WriteLine("3. Delete customer");
            Console.Write("Action: ");

            switch (Console.ReadLine())
            {
                case "1":
                    var customers = await customerService.GetAllAsync();
                    foreach (var c in customers)
                    {
                        c.Displayinfo();
                        //Console.WriteLine($"ID: {c.Id} | {c.FirstName} {c.LastName} | Phone: {c.PhoneNumber} | License: {c.DriverLicense}");
                    }
                    break;

                case "2":
                    Console.Write("First name: ");
                    var firstName = Console.ReadLine() ?? "";
                    Console.Write("Last name: ");
                    var lastName = Console.ReadLine() ?? "";
                    Console.Write("Phone number: ");
                    var phone = Console.ReadLine() ?? "";
                    Console.Write("Email: ");
                    var email = Console.ReadLine() ?? "";
                    Console.Write("Driver license number: ");
                    var license = Console.ReadLine() ?? "";

                    var created = await customerService.CreateAsync(new CreateCustomerDto
                    {
                        FirstName = firstName,
                        LastName = lastName,
                        PhoneNumber = phone,
                        Email = email,
                        DriverLicense = license
                    });
                    Console.WriteLine($"Customer added with ID: {created.Id}");
                    break;

                case "3":
                    Console.Write("Enter customer ID to delete: ");
                    int id = int.Parse(Console.ReadLine()!);
                    await customerService.DeleteAsync(id);
                    Console.WriteLine("Customer deleted.");
                    break;
            }
        }

        static async Task HandleEmployeesMenu(IEmployeeService employeeService)
        {
            Console.WriteLine("\n--- Employees ---");
            Console.WriteLine("1. Show all employees");
            Console.WriteLine("2. Add employee");
            Console.WriteLine("3. Delete employee");
            Console.Write("Action: ");

            switch (Console.ReadLine())
            {
                case "1":
                    var employees = await employeeService.GetAllAsync();
                    foreach (var e in employees)
                    {
                        e.DisplayInfo();
                        //Console.WriteLine($"ID: {e.Id} | {e.FirstName} {e.LastName} | Position: {e.Position} | Salary: {e.Salary} | Branch ID: {e.BranchId}");
                    }
                    break;

                case "2":
                    Console.Write("First name: ");
                    var firstName = Console.ReadLine() ?? "";
                    Console.Write("Last name: ");
                    var lastName = Console.ReadLine() ?? "";
                    Console.Write("Phone number: ");
                    var phone = Console.ReadLine() ?? "";
                    Console.Write("Email: ");
                    var email = Console.ReadLine() ?? "";
                    Console.Write("Position: ");
                    var position = Console.ReadLine() ?? "";
                    Console.Write("Salary: ");
                    decimal salary = decimal.Parse(Console.ReadLine()!);
                    Console.Write("Branch ID: ");
                    int branchId = int.Parse(Console.ReadLine()!);

                    var created = await employeeService.CreateAsync(new CreateEmployeeDto
                    {
                        FirstName = firstName,
                        LastName = lastName,
                        PhoneNumber = phone,
                        Email = email,
                        Position = position,
                        Salary = salary,
                        HireDate = DateTime.Now,
                        BranchId = branchId
                    });
                    Console.WriteLine($"Employee added with ID: {created.Id}");
                    break;

                case "3":
                    Console.Write("Enter employee ID to delete: ");
                    int id = int.Parse(Console.ReadLine()!);
                    await employeeService.DeleteAsync(id);
                    Console.WriteLine("Employee deleted.");
                    break;
            }
        }

        static async Task HandleRentalsMenu(IRentalService rentalService)
        {
            Console.WriteLine("\n--- Rentals ---");
            Console.WriteLine("1. Show all rentals");
            Console.WriteLine("2. Show active rentals");
            Console.WriteLine("3. Create rental");
            Console.WriteLine("4. Complete rental");
            Console.WriteLine("5. Delete rental");
            Console.Write("Action: ");

            switch (Console.ReadLine())
            {
                case "1":
                    var rentals = await rentalService.GetAllAsync();
                    foreach (var r in rentals)
                    {
                        r.DisplayInfo();
                        //Console.WriteLine($"ID: {r.Id} | Car ID: {r.CarId} | Customer ID: {r.CustomerId} | Start: {r.StartDate:g} | Total: {r.TotalPrice}");
                    }
                    break;

                case "2":
                    var activeRentals = await rentalService.GetActiveRentalsAsync();
                    foreach (var r in activeRentals)
                    {
                        r.DisplayInfo();
                        //Console.WriteLine($"ID: {r.Id} | Car ID: {r.CarId} | Customer ID: {r.CustomerId} | Start: {r.StartDate:g}");
                    }
                    break;

                case "3":
                    Console.Write("Car ID: ");
                    int carId = int.Parse(Console.ReadLine()!);
                    Console.Write("Customer ID: ");
                    int customerId = int.Parse(Console.ReadLine()!);

                    var created = await rentalService.CreateAsync(new CreateRentalDto
                    {
                        CarId = carId,
                        CustomerId = customerId,
                        StartDate = DateTime.Now
                    });
                    Console.WriteLine($"Rental created with ID: {created.Id}");
                    break;

                case "4":
                    Console.Write("Enter rental ID: ");
                    int rentalId = int.Parse(Console.ReadLine()!);
                    var rental = await rentalService.GetByIdAsync(rentalId);
                    if (rental == null)
                    {
                        Console.WriteLine("Rental not found.");
                        break;
                    }

                    Console.Write("Rental duration (in hours): ");
                    int hours = int.Parse(Console.ReadLine()!);

                    var completed = await rentalService.CompleteAsync(rentalId, rental.StartDate.AddHours(hours));
                    Console.WriteLine($"Rental completed. Total price: {completed.TotalPrice}");
                    break;

                case "5":
                    Console.Write("Enter rental ID to delete: ");
                    int deleteId = int.Parse(Console.ReadLine()!);
                    await rentalService.DeleteAsync(deleteId);
                    Console.WriteLine("Rental deleted.");
                    break;
            }
        }
    }
}