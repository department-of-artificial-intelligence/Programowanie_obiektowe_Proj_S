namespace Project.Models.Products
{
    public class StandardPizza : Pizza
    {
        public override decimal ProductPrice => ApplyMargin(Ingredients.Sum(i => i.IngredientPrice));



        private StandardPizza() { }
        public StandardPizza(string productName, IEnumerable<Ingredient> ingredients, decimal margin = DefaultMargin) 
            : base(productName, ingredients, margin) { }
    }
}
