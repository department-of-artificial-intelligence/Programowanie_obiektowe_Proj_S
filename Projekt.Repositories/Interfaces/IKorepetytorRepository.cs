using Projekt.Models;

namespace Projekt.Repositories.Interfaces;

public interface IKorepetytorRepository
{
    Task<bool> AddAsync(Korepetytor tutor);
    Task<bool> DeleteAsync(Korepetytor tutor);
    Task<bool> DeleteAsync(int id);
    Task<Korepetytor?> GetByIdAsync(int id);
    Task<List<Korepetytor>> GetAllAsync();
    Task SaveAsync();
}