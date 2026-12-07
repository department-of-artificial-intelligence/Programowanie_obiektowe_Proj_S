using Mapster;
using Microsoft.EntityFrameworkCore;
using Project.DAL;
using Project.Model;
using Project.Model.DataModels;
using Project.Services.DTOs;
using Project.Services.Interfaces;
using Project.Enums;
using Project.Extensions.Extensions;


namespace Project.Services.Services
{
    public class OrderServices(ApplicationDbContext dbContext,
                                IStorageService storageService) : IOrderService
    {
        private readonly ApplicationDbContext _dbContext = dbContext;
        private readonly IStorageService _storageService = storageService;
        public async Task<decimal> ProcessOrder(int orderId)
        {
            var order = await _dbContext.Orders
                             .Include(x => x.Place.Storage.StockItems)
                                .ThenInclude(x => x.Ingridient)
                            .Include(x => x.Items)
                                .ThenInclude(x => x.Dish.Ingridients)
                                    .ThenInclude(x => x.Ingridient)
                            .FirstOrDefaultAsync(x => x.Id == orderId);
            ArgumentNullException.ThrowIfNull(order);

            if (order.Status == OrderStatus.Done)
                throw new InvalidOperationException("Order is already Done");
            if (order.Status == OrderStatus.Canceled)
                throw new InvalidOperationException("Order is Canceled");
            if (order.Items.Count == 0)
                throw new InvalidOperationException("Order is empty");

            Storage storage = order.Place.Storage;
            List<(Ingridient ingridient, decimal quintity)> ingridients = [];

            foreach (var item in order.Items)
            {
                foreach (var dishIngridient in item.Dish.Ingridients)
                {
                    ingridients.Add((dishIngridient.Ingridient, dishIngridient.Quantity * item.Quantity));
                }
            }

            ingridients = ingridients
                .GroupBy(i => i.ingridient.Id)
                .Select(g => (
                    ingridient: g.First().ingridient,
                    quintity: g.Sum(i => i.quintity)
                 ))
                .ToList();


            foreach (var ingridientItem in ingridients)
            {
                StockItem? foundedItem = storage.StockItems
                    .Find(i => i.Ingridient.Id == ingridientItem.ingridient.Id);

                if (foundedItem == null)
                    throw new InvalidOperationException(
                        "ingridient doesn't exist in storage");

                if (foundedItem.Quantity < ingridientItem.quintity)
                    throw new InvalidOperationException(
                        "not enough ingridients in storage");
            }


            try
            {
                
                foreach (var ingridientItem in ingridients)
                {
                    _storageService.UseStock(storage, ingridientItem.ingridient, ingridientItem.quintity);
                }
            }
            catch (Exception e)
            {
                throw new InvalidOperationException("Error with storage: " + e.Message);
            }


            order.Status = OrderStatus.Done;

            await _dbContext.SaveChangesAsync();
            return order.Price;

        }

        public async Task Cancel(int orderId)
        {

            var order = await _dbContext.Orders.FirstOrDefaultAsync(x => x.Id == orderId);
            ArgumentNullException.ThrowIfNull(order);

            if (order.Status == OrderStatus.Done)
                throw new InvalidOperationException("Order is already Done");
            if (order.Status == OrderStatus.Canceled)
                throw new InvalidOperationException("Order is already Canceled");

            order.Status = OrderStatus.Canceled;
            await _dbContext.SaveChangesAsync();
        }

        public async Task AddItem(int orderId, DishDto dish, int quantity)
        {
            ArgumentNullException.ThrowIfNull(dish);
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException("quantity can`t be < 1");

            var order = await _dbContext.Orders
                            .Include(x => x.Place.Menu)
                            .Include(x => x.Items)
                            .FirstOrDefaultAsync(x => x.Id == orderId);
            ArgumentNullException.ThrowIfNull(order);

            if (order.Status != OrderStatus.InProgress)
                throw new InvalidOperationException("Order is not in progress");

            var foundDish = order.Place.Menu
                .Find(d => d.Id == dish.Id);

            if (foundDish == null)
                throw new InvalidOperationException("Dish doesn't exist");

            if (!foundDish.IsAvailable)
                throw new InvalidOperationException("Dish is not available");

            order.Items.Add(new OrderItem(foundDish, quantity));
            await _dbContext.SaveChangesAsync();

        }

        public async Task RemoveItem(int orderId, int dishId)
        {

            var order = await _dbContext.Orders
                                .Include (x => x.Items)
                                    .ThenInclude(x => x.Dish)
                                .FirstOrDefaultAsync(x => x.Id == orderId);
            ArgumentNullException.ThrowIfNull(order);

            if (order.Status != OrderStatus.InProgress)
                throw new InvalidOperationException("Order is not in progress");

            OrderItem? founded = order.Items.Find(i => i.Dish.Id == dishId);
            if (founded == null)
                throw new ArgumentException("Order item doesn`t found");
            _dbContext.OrderItems.Remove(founded);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<decimal> CalculateTotal(int orderId)
        {
            var order = await _dbContext.Orders
                                .Include(x => x.Items)
                                    .ThenInclude(x => x.Dish)
                                .FirstOrDefaultAsync(x => x.Id == orderId);
            ArgumentNullException.ThrowIfNull(order);
            return order.Items.Sum(i => i.GetLineTotal());
        }


    }
}
