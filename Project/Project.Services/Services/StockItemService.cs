

using Microsoft.EntityFrameworkCore;
using Project.DAL;
using Project.Model;
using Project.Model.DataModels;
using Project.Services.Interfaces;

namespace Project.Services.Services
{
    public class StockItemService(ApplicationDbContext dbContext) : IStockItemService
    {
        private readonly ApplicationDbContext _dbContext = dbContext;
        public async Task Increase(int stockItemId, decimal quantity)
        {
            var stockItem = await _dbContext.StockItems.FirstOrDefaultAsync(x => x.Id == stockItemId);
            ArgumentNullException.ThrowIfNull(stockItem);

            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "must be > 0");
            stockItem.Quantity += quantity;
            await _dbContext.SaveChangesAsync();
        }
        public async Task Decrease(int stockItemId, decimal quantity)
        {
            var stockItem = await _dbContext.StockItems.FirstOrDefaultAsync(x => x.Id == stockItemId);
            ArgumentNullException.ThrowIfNull(stockItem);

            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "must be > 0");
            if (stockItem.Quantity - quantity < 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Not enough stock items for this operation");
            stockItem.Quantity -= quantity;

            await _dbContext.SaveChangesAsync();
        }

    }
}
