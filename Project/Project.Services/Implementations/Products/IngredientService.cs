using Project.Models.ENUMS;
using Project.Models.Products;
using Project.Services.Abstractions.Products;

namespace Project.Services.Implementations.Products;

public class IngredientService : IIngredientService
{
    public Ingredient Create(string ingredientName, decimal ingredientPrice, IngredientCategory category)
    {
        if (string.IsNullOrWhiteSpace(ingredientName))
            throw new ArgumentException("Nazwa składnika jest wymagana.", nameof(ingredientName));
        if (ingredientPrice <= 0)
            throw new ArgumentOutOfRangeException(nameof(ingredientPrice), "Składnik musi mieć cene większą od 0.");

        return new Ingredient(ingredientName.Trim(), ingredientPrice, category);
    }
}
