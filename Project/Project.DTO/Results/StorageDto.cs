using System.Linq;
using System.Collections.Generic;

namespace Project.Services.DTOs;

public class StorageDto
{
    public decimal MaxCapacity { get; set; }
    public decimal StockValue => StockItems.Sum(i => i.Quantity * i.Ingridient.UnitPrice);
    public List<StockItemDto> StockItems { get; set; } = new();
}
