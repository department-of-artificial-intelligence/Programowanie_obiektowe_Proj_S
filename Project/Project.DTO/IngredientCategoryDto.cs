namespace Project.DTO
{
    public class IngredientCategoryDto
    {
        public string Category {  get; set; } = string.Empty;
        public int Count { get; set; }
        public List<string> Ingredients { get; set; } = new();
    }
}
