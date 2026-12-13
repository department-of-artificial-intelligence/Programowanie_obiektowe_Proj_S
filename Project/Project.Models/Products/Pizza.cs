namespace Project.Models.Products
{
    public abstract class Pizza : Product
    {
        public const decimal DefaultMargin = 0.30m;

        public List<Ingredient> Ingredients { get; set; } = new();
        public decimal Margin { get; set; }



        protected Pizza() { }
        protected Pizza(string productName, IEnumerable<Ingredient> ingredients, decimal margin = DefaultMargin) 
            : base(productName)
        {
            Ingredients = ingredients.ToList();
            Margin = margin;
        }

        protected decimal ApplyMargin(decimal cost)
        {
            return Math.Round(cost * (1 + Margin), 2, MidpointRounding.AwayFromZero);
        }
    }
}
