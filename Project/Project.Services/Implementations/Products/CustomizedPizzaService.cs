using Project.Models.Products;
using Project.Services.Abstractions.Products;

namespace Project.Services.Implementations.Products;

public class CustomizedPizzaService : PizzaService, ICustomizedPizzaService
{
    public CustomizedPizza Create(StandardPizza basePizza, IReadOnlyList<Ingredient> added, IReadOnlyList<Ingredient> removed)
    {
        var finalIngredients = BuildFinalIngredients(basePizza, added, removed);
        ValidatePizza(finalIngredients, basePizza.Margin);  

        return new CustomizedPizza(basePizza, finalIngredients, added, removed);
    }

    private static List<Ingredient> BuildFinalIngredients(StandardPizza basePizza, IReadOnlyList<Ingredient> added, IReadOnlyList<Ingredient> removed)
    {
        ArgumentNullException.ThrowIfNull(basePizza);
        ArgumentNullException.ThrowIfNull(added);
        ArgumentNullException.ThrowIfNull(removed);

        if (added.Any(a => removed.Contains(a)))
            throw new ArgumentException("Składnik nie może być jednocześnie dodany i usunięty.");

        var result = basePizza.Ingredients.ToList();

        foreach (var ingredient in removed)
        {
            if (!result.Remove(ingredient))
                throw new ArgumentException($"Nie można usunąć składnika: {ingredient.IngredientName}, którego nie ma w pizzy.", nameof(removed));
        }

        result.AddRange(added);
        return result;
    }

    public string GetDescription(CustomizedPizza pizza)
    {
        ArgumentNullException.ThrowIfNull(pizza);
        var changes = pizza.AddedIngredients.Select(a => $"+ {a.IngredientName}")
            .Concat(pizza.RemovedIngredients.Select(r => $"- {r.IngredientName}")).ToList();

        return changes.Count == 0 ? pizza.ProductName : $"{pizza.ProductName} ({string.Join(", ", changes)})";
    }
}
