using Microsoft.EntityFrameworkCore;
using Gemini.DAL;
using Gemini.dataModel;
using Gemini.DTO;

namespace Gemini.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly PharmacyDbContext _context;

        public CategoryService(PharmacyDbContext context)
        {
            _context = context;
        }

        public List<CategoryDto> GetAll()
        {
            return _context.Categories
                .AsNoTracking()
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToList();
        }

        public CategoryDto? GetById(int id)
        {
            return _context.Categories
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .FirstOrDefault();
        }

        public void Add(CreateCategoryDto dto)
        {
            _context.Categories.Add(new Category { Name = dto.Name });
            _context.SaveChanges();
        }
    }
}