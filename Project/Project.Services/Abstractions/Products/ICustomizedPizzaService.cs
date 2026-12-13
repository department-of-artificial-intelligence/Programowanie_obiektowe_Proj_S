using Project.Models.Products;

namespace Project.Services.Abstractions.Products;

public interface ICustomizedPizzaService : IPizzaService
{
    CustomizedPizza Create(StandardPizza basePizza, IReadOnlyList<Ingredient> added, IReadOnlyList<Ingredient> removed);
    string GetDescription(CustomizedPizza pizza);
}
