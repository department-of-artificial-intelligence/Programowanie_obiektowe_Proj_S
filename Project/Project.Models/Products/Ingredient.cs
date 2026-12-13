using Project.Models.ENUMS;

namespace Project.Models.Products
{
    public class Ingredient
    {

        public int Id { get; set; }
        public string IngredientName { get; set; } = string.Empty;
        public decimal IngredientPrice { get; set; }
        public IngredientCategory Category { get; set; }



        private Ingredient() { }
        public Ingredient(string ingredientName, decimal ingredientPrice, IngredientCategory category)
        {
            IngredientName = ingredientName;
            IngredientPrice = ingredientPrice;
            Category = category;
        }
    }
}
