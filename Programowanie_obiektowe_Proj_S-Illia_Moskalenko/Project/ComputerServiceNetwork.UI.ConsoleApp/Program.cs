using ComputerServiceNetwork.DAL;
using ComputerServiceNetwork.dataModel;
using ComputerServiceNetwork.Logic;
using System;
using System.Collections.Generic;

namespace ComputerServiceNetwork.UI.ConsoleApp {
    internal class Program {
        static void Main(string[] args) {
            var centerRepo = new InMemoryRepository<ServiceCenter>(c => c.Id);
            var orderRepo = new InMemoryRepository<Order>(o => o.Id);
            var userRepo = new InMemoryRepository<User>(u => u.Id);

            var manager = new NetworkManager(centerRepo, orderRepo, userRepo);

            var client1 = new Client { Id = 1, FullName = "Jan Kowalski", Phone = "500-100-200", Email = "jan@mail.pl" };
            var tech1 = new Technician { Id = 2, FullName = "Piotr Nowak", Specialization = "Laptops & GPU", Phone = "500-200-300", Email = "piotr@service.pl" };
            var tech2 = new Technician { Id = 3, FullName = "Anna Zielińska", Specialization = "Motherboards", IsBusy = true, Phone = "500-300-400", Email = "anna@service.pl" };

            userRepo.Add(client1);
            userRepo.Add(tech1);
            userRepo.Add(tech2);

            var center = new ServiceCenter { Id = 1, City = "Częstochowa", Address = "al. NMP 15" };
            center.Staff.AddRange(new[] { tech1, tech2 });
            centerRepo.Add(center);

            var ram = new SparePart { Id = 1, Name = "DDR5 16GB", Price = 250m, QuantityInStock = 2 };
            var ssd = new SparePart { Id = 2, Name = "NVMe 1TB", Price = 320m, QuantityInStock = 10 };

            manager.RegisterOrder(new Order {
                Id = 101,
                Client = client1,
                Technician = tech1,
                Device = new Device { Id = 1, Model = "Lenovo Legion 5", SerialNumber = "SN998877", Type = DeviceType.Laptop, IssueDescription = "Overheating" },
                LaborCost = 150m,
                Status = OrderStatus.Closed,
                CompletedAt = DateTime.Now,
                UsedParts = new List<SparePart> { ram }
            });

            manager.RegisterOrder(new Order {
                Id = 102,
                Client = client1,
                Technician = tech2,
                Device = new Device { Id = 2, Model = "RTX 4060", SerialNumber = "SN112233", Type = DeviceType.GPU, IssueDescription = "No display" },
                LaborCost = 200m,
                Status = OrderStatus.InProgress,
                UsedParts = new List<SparePart> { ssd }
            });

            Console.WriteLine("=== ORDERS (DTO) ===");
            foreach (var dto in manager.GetAllOrderDtos()) {
                Console.WriteLine($"#{dto.Id} | {dto.DeviceModel} | Client: {dto.ClientName} | Tech: {dto.TechnicianName} | {dto.TotalCost} PLN [{dto.Status}]");
            }

            Console.WriteLine("\n=== TECHNICIAN STATS (DTO) ===");
            foreach (var stat in manager.GetTechnicianStatistics()) {
                Console.WriteLine($"{stat.FullName} ({stat.Specialization}): Completed={stat.CompletedOrdersCount}, Revenue={stat.TotalRevenue} PLN");
            }

            Console.WriteLine($"\nAverage cost: {manager.GetAverageOrderCost():F2} PLN");
            Console.WriteLine($"Completed revenue: {manager.GetCompletedTotalRevenue():F2} PLN");
        }
    }
}