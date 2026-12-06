using Project.Model;
using Project.Model.DataModels;
using Project.Services.DTOs;

namespace Project.Services.Interfaces;

public interface IIngridientService
{
    public Task UpdatePrice(int ingridientId, decimal newPrice);
    public Task AddIngridient(CreateIngridientDto newIngridient);
}