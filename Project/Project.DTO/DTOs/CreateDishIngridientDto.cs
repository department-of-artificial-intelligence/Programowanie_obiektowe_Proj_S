using Project.Model.DataModels;

namespace Project.Services.DTOs;

public class CreateDishIngridientDto
{
    public int IngridientId { get; set; }
    public decimal Quantity { get; set; }
}
