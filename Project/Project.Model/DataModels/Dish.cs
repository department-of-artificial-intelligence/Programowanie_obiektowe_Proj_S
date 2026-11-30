using Project.Model.DataModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Project.Model
{
    public class Dish
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string PortionSize { get; set; } = string.Empty;
        public List<DishIngridient> Ingridients { get; set; } = new();
        public bool IsAvailable { get; set; }

        public Dish() { }

        public Dish(int id, string name, string description, decimal price, string portionSize, List<DishIngridient> ingridients, bool isAvailable)
        {
            Id = id;
            Name = name;
            Description = description;
            Price = price;
            PortionSize = portionSize;
            Ingridients = ingridients;
            IsAvailable = isAvailable;
        }

        public override string ToString()
        {
            var ingredientsList = Ingridients != null && Ingridients.Count > 0
                ? string.Join("\n  - ", Ingridients.Select(i => $"{i.Ingridient?.Name ?? "Brak"} ({i.Quantity} {i.Ingridient?.Unit ?? ""})"))
                : "Brak składników";

            return
$@"----------------------------------------
Danie: {Name} (ID: {Id})
Opis: {Description}
Cena sprzedaży: {Price}
Wielkość porcji: {PortionSize}
Dostępność: {(IsAvailable ? "Dostępne" : "Niedostępne")}
Składniki:
- {ingredientsList}";
        }
    }
}
