namespace BudgetSystem.DTO.Categories;

public class CreateCategoryDto {
    public string Name { get; set; } = string.Empty;
    public decimal? Limit { get; set; }
}
