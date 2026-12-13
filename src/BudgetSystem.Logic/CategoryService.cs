using Microsoft.EntityFrameworkCore;
using BudgetSystem.DAL;
using BudgetSystem.DTO.Categories;
using BudgetSystem.Logic.Interfaces;
using BudgetSystem.Logic.Mapping;
using BudgetSystem.Model;

namespace BudgetSystem.Logic;

public class CategoryService : ICategoryService {
    private readonly ApplicationDbContext _context;

    public CategoryService(ApplicationDbContext context) {
        _context = context;
    }

    public List<CategoryResult> GetAll() {
        var kategorie = _context.Categories.AsNoTracking().OrderBy(c => c.Name).ToList();
        return kategorie.Select(c => c.ToResult()).ToList();
    }

    public CategoryResult Create(CreateCategoryDto dto) {
        if (_context.Categories.Any(c => c.Name == dto.Name.Trim()))
            throw new InvalidOperationException($"Kategoria '{dto.Name.Trim()}' już istnieje.");

        var kategoria = new Category(dto.Name, dto.Limit);
        _context.Categories.Add(kategoria);
        _context.SaveChanges();
        return kategoria.ToResult();
    }

    public CategoryResult SetLimit(int categoryId, decimal? limit) {
        var kategoria = _context.Categories.Find(categoryId)
            ?? throw new ArgumentException($"Nie ma kategorii o ID {categoryId}.");
        kategoria.SetLimit(limit);
        _context.SaveChanges();
        return kategoria.ToResult();
    }

    public void Delete(int categoryId) {
        var kategoria = _context.Categories.Find(categoryId)
            ?? throw new ArgumentException($"Nie ma kategorii o ID {categoryId}.");
        if (_context.Expenses.Any(e => e.CategoryId == categoryId))
            throw new InvalidOperationException($"Kategoria '{kategoria.Name}' ma przypisane wydatki - nie można jej usunąć.");
        _context.Categories.Remove(kategoria);
        _context.SaveChanges();
    }
}
