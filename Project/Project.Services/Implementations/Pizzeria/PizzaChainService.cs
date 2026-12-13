using Project.Models.Pizzeria;
using Project.Models.Products;
using Project.Services.Abstractions.Pizzeria;

namespace Project.Services.Implementations.Pizzeria;

public class PizzaChainService : IPizzaChainService
{
    public PizzaChain Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nazwa sieci jest wymagana.", nameof(name));

        return new PizzaChain(name.Trim());
    }

    public void AddIngredient(PizzaChain chain, Ingredient ingredient)
    {
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(ingredient);
        if (chain.Ingredients.Any(i => i.IngredientName == ingredient.IngredientName))
            throw new InvalidOperationException("Taki składnik już istnieje.");

        chain.Ingredients.Add(ingredient);
    }

    public void AddProduct(PizzaChain chain, Product product)
    {
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(product);
        if (product is CustomizedPizza)
            throw new ArgumentException("Pizza z modyfikacjami nie należy do menu.");
        if (chain.Products.Any(p => p.ProductName == product.ProductName))
            throw new InvalidOperationException("Produkt o tej nazwie już jest w menu.");

        chain.Products.Add(product);
    }

    public void AddBranch(PizzaChain chain, Branch branch)
    {
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(branch);
        if (chain.Branches.Contains(branch))
            throw new InvalidOperationException("Ten oddział już należy do sieci.");

        chain.Branches.Add(branch);
    }
}
