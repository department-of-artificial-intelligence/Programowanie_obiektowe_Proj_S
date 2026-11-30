using ComputerServiceNetwork.DAL;
using ComputerServiceNetwork.dataModel;
using ComputerServiceNetwork.Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComputerServiceNetwork.Tests {
    public class NetworkManagerTests {
        private NetworkManager CreateManagerWithSampleData() {
            var centerRepo = new InMemoryRepository<ServiceCenter>(c => c.Id);
            var orderRepo = new InMemoryRepository<Order>(o => o.Id);
            var userRepo = new InMemoryRepository<User>(u => u.Id);

            var client = new Client { Id = 1, FullName = "Jan Kowalski" };
            var tech1 = new Technician { Id = 2, FullName = "Piotr Nowak", Specialization = "Laptops" };
            var tech2 = new Technician { Id = 3, FullName = "Anna Zielinska", Specialization = "GPU" };

            userRepo.Add(client);
            userRepo.Add(tech1);
            userRepo.Add(tech2);

            var ram = new SparePart { Id = 1, Name = "DDR5", Price = 250m, QuantityInStock = 5 };

            orderRepo.Add(new Order {
                Id = 101,
                Client = client,
                Technician = tech1,
                Device = new Device { Id = 1, Model = "Legion 5", Type = DeviceType.Laptop },
                LaborCost = 150m,
                Status = OrderStatus.Closed,
                UsedParts = new List<SparePart> { ram }
            });

            orderRepo.Add(new Order {
                Id = 102,
                Client = client,
                Technician = tech2,
                Device = new Device { Id = 2, Model = "RTX 4060", Type = DeviceType.GPU },
                LaborCost = 200m,
                Status = OrderStatus.InProgress
            });

            return new NetworkManager(centerRepo, orderRepo, userRepo);
        }

        [Fact]
        public void GetAverageOrderCost_ShouldReturnCorrectAverage() {
            // Arrange
            var manager = CreateManagerWithSampleData();

            // Act (Order 101 = 150 + 250 = 400; Order 102 = 200; Average = 300)
            var average = manager.GetAverageOrderCost();

            // Assert
            Assert.Equal(300m, average);
        }

        [Fact]
        public void GetCompletedTotalRevenue_ShouldSumOnlyClosedOrders() {
            // Arrange
            var manager = CreateManagerWithSampleData();

            // Act (Only Order 101 is Closed -> 400 PLN)
            var revenue = manager.GetCompletedTotalRevenue();

            // Assert
            Assert.Equal(400m, revenue);
        }

        [Fact]
        public void RegisterOrder_NegativeLaborCost_ShouldThrowArgumentException() {
            // Arrange
            var manager = CreateManagerWithSampleData();
            var invalidOrder = new Order { Id = 999, LaborCost = -50m };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => manager.RegisterOrder(invalidOrder));
        }

        [Fact]
        public void GetAllOrderDtos_ShouldMapEntitiesToFlatDtos() {
            // Arrange
            var manager = CreateManagerWithSampleData();

            // Act
            var dtos = manager.GetAllOrderDtos();

            // Assert
            Assert.Equal(2, dtos.Count);
            Assert.Contains(dtos, d => d.Id == 101 && d.ClientName == "Jan Kowalski" && d.TotalCost == 400m);
        }
    }
}