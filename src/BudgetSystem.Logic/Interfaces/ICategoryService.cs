using BudgetSystem.DTO.Categories;

namespace BudgetSystem.Logic.Interfaces;

public interface ICategoryService {
    List<CategoryResult> GetAll();
    CategoryResult Create(CreateCategoryDto dto);
    CategoryResult SetLimit(int categoryId, decimal? limit);
    void Delete(int categoryId);
}
