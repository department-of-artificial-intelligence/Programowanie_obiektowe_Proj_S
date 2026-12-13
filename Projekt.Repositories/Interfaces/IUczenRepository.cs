using Projekt.Models;
using Projekt.Models.Enums;

namespace Projekt.Repositories.Interfaces;

public interface IUczenRepository
{
    Task<bool> AddAsync(Uczen uczen);
    Task<bool> DeleteAsync(Uczen uczen);
    Task<bool> DeleteAsync(int id);
    Task<Uczen?> GetByIdAsync(int id);
    Task<Uczen?> GetAsync(string fname, string lname);
    Task<List<Uczen>> GetAllAsync();
    Task<List<Uczen>> GetByStudyLevelAsync(PoziomNauczania level);
    Task SaveAsync();
}