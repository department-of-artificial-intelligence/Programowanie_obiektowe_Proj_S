using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.Extensions.Msal;
using Project.DAL;
using Project.Model;
using Project.Model.DataModels;
using Project.Services.DTOs;
using Project.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Services.Services;

    public class StorageServices(ApplicationDbContext dbContext) : IStorageService
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    public async Task AddStock(int storageId, int ingridientId, decimal quantity)
    {
        var ingridient = await _dbContext.Ingridients.FirstOrDefaultAsync(x => x.Id == ingridientId);
        ArgumentNullException.ThrowIfNull(ingridient);

        var storage = await _dbContext.Storages
                               .Include(x => x.StockItems)
                                    .ThenInclude(x => x.Ingridient)
                               .FirstOrDefaultAsync(x => x.Id == storageId);
        ArgumentNullException.ThrowIfNull(storage);

        if (storage.StockItems.Count >= storage.MaxCapacity)
            throw new ArgumentOutOfRangeException(nameof(storage.MaxCapacity), "Storage out of space");
        

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Nie może być <=0");
        
        StockItem? foundedStock = storage.StockItems
        .Find(i => i.Ingridient.Id == ingridient.Id);
        if (foundedStock != null)
        {
            foundedStock.Quantity += quantity;
        } else
        {
            StockItem item = new StockItem(ingridient, quantity);
            storage.StockItems.Add(item);
            
        }
        await _dbContext.SaveChangesAsync();

    }
    public void UseStock(Model.Storage storage, Ingridient ingridient, decimal quantity)

    {
        ArgumentNullException.ThrowIfNull(storage);
        ArgumentNullException.ThrowIfNull(ingridient);
        if (quantity < 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity can`t be < 0");
        StockItem? foundedStockItem = storage.StockItems.Find(i => i.Ingridient.Id == ingridient.Id);
        ArgumentNullException.ThrowIfNull(foundedStockItem);
        if (foundedStockItem.Quantity - quantity < 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Not enough stock items for this operation");
        foundedStockItem.Quantity -= quantity;
    }

    public async Task<List<StockItemDto>> GetLowStockItems(int storageId)
    {
        var storage = await _dbContext.Storages
                       .Include(x => x.StockItems)
                            .ThenInclude(x => x.Ingridient)
                       .FirstOrDefaultAsync(x => x.Id == storageId);
        ArgumentNullException.ThrowIfNull(storage);

        return storage.StockItems.FindAll(i => i.IsLowStock()).Adapt<List<StockItemDto>>();
    }

    public async Task<decimal> GetStockValue(int storageId)
    {
        var storage = await _dbContext.Storages
                       .Include(x => x.StockItems)
                            .ThenInclude(x => x.Ingridient)
                       .FirstOrDefaultAsync(x => x.Id == storageId);
        ArgumentNullException.ThrowIfNull(storage);

        return storage.StockItems.Sum(i => i.Quantity * i.Ingridient.UnitPrice);
    }
}

