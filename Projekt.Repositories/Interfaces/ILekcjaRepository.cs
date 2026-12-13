using Projekt.Models;
using Projekt.Models.Enums;

namespace Projekt.Repositories.Interfaces;

public interface ILekcjaRepository
{
    Task<bool> AddAsync(Lekcja lekcja);
    Task<bool> DeleteAsync(Lekcja lekcja);
    Task<bool> DeleteAsync(int id);
    Task<Lekcja?> GetByIdAsync(int id);
    Task<Lekcja?> GetByDateAsync(DateTime date);
    Task<List<Lekcja>> GetAllAsync();
    Task<List<Lekcja>> GetWithStatusAsync(StatusLekcji status);
    Task SaveAsync();
}