using Microsoft.EntityFrameworkCore;
using Projekt.Models;
using Projekt.Models.Enums;
using Projekt.Repositories.Data;
using Projekt.Repositories.Interfaces;

namespace Projekt.Repositories.Ef;

public class EfLekcjaRepository(AppDbContext db) : ILekcjaRepository
{
    // uzywamy tego po to zeby nie ladowac za kazdym razem tych samych tabeli
    private IQueryable<Lekcja> Lessons =>
        db.Lekcje
          .Include(l => l.Students)
          .Include(l => l.Payments)
          .Include(l => l.Tutor).ThenInclude(t => t.Przedmiot)
          .Include(l => l.Subject);

    public async Task<bool> AddAsync(Lekcja lekcja)
    {
        if (lekcja == null) return false;
        db.Lekcje.Add(lekcja);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Lekcja lekcja) =>
        lekcja != null && await DeleteAsync(lekcja.Id);

    public async Task<bool> DeleteAsync(int id)
    {
        var lekcja = await db.Lekcje.FindAsync(id);
        if (lekcja == null) return false;
        db.Lekcje.Remove(lekcja);
        await db.SaveChangesAsync();
        return true;
    }

    public Task<Lekcja?> GetByIdAsync(int id) => Lessons.FirstOrDefaultAsync(l => l.Id == id);
    public Task<Lekcja?> GetByDateAsync(DateTime date) => Lessons.FirstOrDefaultAsync(l => l.StartDate == date);
    public Task<List<Lekcja>> GetAllAsync() => Lessons.ToListAsync();
    public Task<List<Lekcja>> GetWithStatusAsync(StatusLekcji status) =>
        Lessons.Where(l => l.Status == status).ToListAsync();
    public Task SaveAsync() => db.SaveChangesAsync();
}