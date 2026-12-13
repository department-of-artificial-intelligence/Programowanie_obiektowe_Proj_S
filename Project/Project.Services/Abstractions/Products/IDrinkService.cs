using Project.Models.Products;

namespace Project.Services.Abstractions.Products;

public interface IDrinkService : IProductService
{
    Drink Create(string productName, decimal listPrice, double drinkCapacityL);
}
