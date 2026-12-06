using Project.Model;
using Project.Model.DataModels;

namespace Project.Services.Interfaces;

public interface IIngridientService
{
    public Task UpdatePrice(int ingridientId, decimal newPrice);
}