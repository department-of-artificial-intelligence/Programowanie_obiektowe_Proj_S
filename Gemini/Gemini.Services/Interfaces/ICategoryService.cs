using Gemini.DTO;

namespace Gemini.Services
{
    public interface ICategoryService
    {
        List<CategoryDto> GetAll();
        CategoryDto? GetById(int id);
        void Add(CreateCategoryDto dto);
    }
}