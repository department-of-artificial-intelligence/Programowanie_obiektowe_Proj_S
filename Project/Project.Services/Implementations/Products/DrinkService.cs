using Project.Models.Products;
using Project.Services.Abstractions.Products;

namespace Project.Services.Implementations.Products;

public class DrinkService : ProductService, IDrinkService
{
    public Drink Create(string productName, decimal listPrice, double drinkCapacityL)
    {
        ValidateProduct(productName);
        if (listPrice <= 0)
            throw new ArgumentOutOfRangeException(nameof(listPrice), "Produkt musi mieć cene większą od 0.");
        if (drinkCapacityL <= 0)
            throw new ArgumentOutOfRangeException(nameof(drinkCapacityL), "Produkt musi mieć pojemność większą od 0.");

        return new Drink(productName.Trim(), listPrice, drinkCapacityL);
    }
}
