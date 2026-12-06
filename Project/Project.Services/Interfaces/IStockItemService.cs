namespace Project.Services.Interfaces;

public interface IStockItemService
{
    Task Increase(int stockItemId, decimal quantity);

    Task Decrease(int stockItemId, decimal quantity);
}