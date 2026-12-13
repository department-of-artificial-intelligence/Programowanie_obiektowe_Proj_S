using Project.Models.ENUMS;
using Project.Models.Products;

namespace Project.Services.Abstractions.Products;

public interface IIngredientService
{
    Ingredient Create(string ingredientName, decimal ingredientPrice, IngredientCategory category);
}
