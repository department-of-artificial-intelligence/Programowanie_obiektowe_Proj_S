using Project.Models.Products;

namespace Project.Services.Abstractions.Products;

public interface IStandardPizzaService : IPizzaService
{
    StandardPizza Create(string productName, IEnumerable<Ingredient> ingredients, decimal margin = Pizza.DefaultMargin);
}
