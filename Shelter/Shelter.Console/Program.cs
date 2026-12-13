using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shelter.DAL;
using Shelter.Interfaces;
using Shelter.Model.DataModels;
using Shelter.Services;
IHost _host = Host.CreateDefaultBuilder().ConfigureServices((context, services) =>
{
var cns = context.Configuration.GetConnectionString("DefaultConnection");
services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(cns));
    }).Build();
var context = _host.Services.GetService<ApplicationDbContext>();
if (context != null)
{
    context.Database.Migrate();
    context.Database.EnsureCreated();
    Dog dog = new Dog("Reksio", 5, 2.5, "Ciuwawa");
    Cat cat = new Cat("Wosek", 3, 1.5, "Perski");
    Employee employee = new Employee("Jan", "Kowalski", "Manager", 10000);
    AnimalShelter shelter = new AnimalShelter("Schronisko Wrocław", "Wroclaw Ul. Przykladowa 6");
    shelter.AddAnimal(dog);
    shelter.AddAnimal(cat);
    shelter.AddEmployee(employee);
    context.Shelters.Add(shelter);
    context.Animals.Add(dog);
    context.Animals.Add(cat);
    context.Dogs.Add(dog);
    context.Cats.Add(cat);
    context.Employees.Add(employee);
    context.SaveChanges();

    Console.WriteLine("\nODCZYT ZWIERZĄT");

    var animals = context.Animals
        .Include(a => a.CurrentShelter)
        .ToList();

    foreach (var animal in animals)
    {
        Console.WriteLine($"ID: {animal.Id}, Imię: {animal.Name}, Wiek: {animal.Age}, Schronisko: {animal.CurrentShelter?.Name}");
    }
}
