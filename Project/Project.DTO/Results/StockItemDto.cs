namespace Project.Services.DTOs;

public class StockItemDto
{
    public IngridientDto Ingridient { get; set; } = null!;
    public int IngridientId => Ingridient.Id;
    public string IngridientName => Ingridient.Name;
    public decimal Quantity { get; set; }
    public decimal MinimumQuantity { get; set; }
}
