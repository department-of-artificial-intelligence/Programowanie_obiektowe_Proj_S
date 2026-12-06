using Project.Model;
using Project.Model.DataModels;
using Project.Services.DTOs;

namespace Project.Services.Interfaces;

public interface IStorageService
{
    Task AddStock(
        int storageId, int ingridientId, decimal quantity);

    void UseStock(
        Storage storage, Ingridient ingridient, decimal quantity);

    Task<List<StockItemDto>> GetLowStockItems(int storageId);

    Task<decimal> GetStockValue(int storageId);
}