using Project.Models.Products;

namespace Project.Services.Abstractions.Products;

public interface IPizzaService : IProductService
{
    void ValidatePizza(IEnumerable<Ingredient> ingredients, decimal margin);
    void ValidateIngredients(IReadOnlyCollection<Ingredient> ingredients);
}
