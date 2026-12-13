using BudgetSystem.DTO.Categories;
using BudgetSystem.Logic.Interfaces;
using BudgetSystem.Utils;

namespace BudgetSystem.UI.ConsoleApp.Views;

public class CategoriesView : MenuView {
    private readonly ICategoryService _categoryService;

    public CategoriesView(ICategoryService categoryService) {
        _categoryService = categoryService;
    }

    protected override string Title => "KATEGORIE";

    protected override List<(string Key, string Label, Action Action)> Options => [
        ("1", "Lista kategorii", () => _categoryService.GetAll().Print()),
        ("2", "Dodaj kategorię", Create),
        ("3", "Ustaw limit miesięczny kategorii", SetLimit),
        ("4", "Usuń kategorię", Delete),
    ];

    private void Create() {
        var dto = new CreateCategoryDto {
            Name = ConsoleInput.ReadString("Nazwa kategorii: "),
            Limit = ConsoleInput.ReadOptionalDecimal("Limit miesięczny (puste = brak): ")
        };
        var wynik = _categoryService.Create(dto);
        ConsoleInput.Success($"Dodano: {wynik}");
    }

    private void SetLimit() {
        _categoryService.GetAll().Print();
        int id = ConsoleInput.ReadInt("ID kategorii: ");
        decimal? limit = ConsoleInput.ReadOptionalDecimal("Nowy limit (puste = usuń limit): ");
        var wynik = _categoryService.SetLimit(id, limit);
        ConsoleInput.Success($"Zapisano: {wynik}");
    }

    private void Delete() {
        _categoryService.GetAll().Print();
        int id = ConsoleInput.ReadInt("ID kategorii do usunięcia: ");
        _categoryService.Delete(id);
        ConsoleInput.Success("Kategoria usunięta.");
    }
}
