using Project.Models.Pizzeria;
using Project.Models.Products;

namespace Project.Services.Abstractions.Pizzeria;

public interface IPizzaChainService
{
    PizzaChain Create(string name);
    void AddIngredient(PizzaChain chain, Ingredient ingredient);
    void AddProduct(PizzaChain chain, Product product);
    void AddBranch(PizzaChain chain, Branch branch);
}
