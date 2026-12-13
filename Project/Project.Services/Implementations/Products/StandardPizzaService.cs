using Project.Models.Products;
using Project.Services.Abstractions.Products;

namespace Project.Services.Implementations.Products;

public class StandardPizzaService : PizzaService, IStandardPizzaService
{
    public StandardPizza Create(string productName, IEnumerable<Ingredient> ingredients, decimal margin = Pizza.DefaultMargin)
    {
        ValidateProduct(productName);
        ValidatePizza(ingredients, margin);

        return new StandardPizza(productName.Trim(), ingredients, margin);
    }
}
