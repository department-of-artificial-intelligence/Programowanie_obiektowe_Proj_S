using Project.Models.ENUMS;
using Project.Models.Products;
using Project.Services.Abstractions.Products;

namespace Project.Services.Implementations.Products;

public abstract class PizzaService : ProductService, IPizzaService
{
    public void ValidatePizza(IEnumerable<Ingredient> ingredients, decimal margin)
    {
        ArgumentNullException.ThrowIfNull(ingredients);
        if (margin < 0)
            throw new ArgumentOutOfRangeException(nameof(margin), "Marża nie może być ujemna.");

        var list = ingredients.ToList();
        ValidateIngredients(list);
    }

    public void ValidateIngredients(IReadOnlyCollection<Ingredient> ingredients)
    {
        if (ingredients.Count(i => i.Category == IngredientCategory.Dough) != 1)
            throw new ArgumentException("Pizza musi mieć dokładnie jedno ciasto.");
        if (!ingredients.Any(i => i.Category == IngredientCategory.Sauce))
            throw new ArgumentException("Pizza musi mieć co najmniej jeden sos.");
    }
}
