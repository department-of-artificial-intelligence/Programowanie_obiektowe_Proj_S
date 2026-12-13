namespace Project.Models.Products
{
    public class CustomizedPizza : Pizza
    {
        public StandardPizza BasePizza { get; set; } = null!;
        public List<Ingredient> AddedIngredients { get; set; } = new();
        public List<Ingredient> RemovedIngredients { get; set; } = new();

        public override decimal ProductPrice => 
            BasePizza.ProductPrice + ApplyMargin(AddedIngredients.Sum(i => i.IngredientPrice));



        private CustomizedPizza() { }
        public CustomizedPizza(StandardPizza basePizza, List<Ingredient> finalIngredients, IReadOnlyList<Ingredient> added, IReadOnlyList<Ingredient> removed) 
            : base(basePizza.ProductName, finalIngredients, basePizza.Margin)
        {
            BasePizza = basePizza;
            AddedIngredients.AddRange(added);
            RemovedIngredients.AddRange(removed);
        }
    }
}
