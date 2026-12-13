using Project.Models.Products;

namespace Project.Models.Pizzeria
{
    public class PizzaChain
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<Product> Products { get; set; } = new();
        public List<Ingredient> Ingredients { get; set; } = new();
        public List<Branch> Branches { get; set; } = new();



        private PizzaChain() { }
        public PizzaChain(string name)
        {
            Name = name;
        }
    }
}
