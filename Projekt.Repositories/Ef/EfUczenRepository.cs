using Microsoft.EntityFrameworkCore;
using Projekt.Models;
using Projekt.Models.Enums;
using Projekt.Repositories.Data;
using Projekt.Repositories.Interfaces;

namespace Projekt.Repositories.Ef;

public class EfUczenRepository(AppDbContext db) : IUczenRepository
{
    public async Task<bool> AddAsync(Uczen uczen)
    {
        if (uczen == null) return false;

        db.Uczniowie.Add(uczen);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Uczen uczen) =>
        uczen != null && await DeleteAsync(uczen.Id);

    public async Task<bool> DeleteAsync(int id)
    {
        var uczen = await db.Uczniowie.FindAsync(id);
        if (uczen == null) return false;

        bool hasActiveLessons = await db.Lekcje.AnyAsync(l =>
        l.Status != StatusLekcji.Odwolana &&
        l.Status != StatusLekcji.Zakonczona &&
        l.Students.Any(s => s.Id == id));

        if (hasActiveLessons) return false;

        db.Uczniowie.Remove(uczen);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<Uczen?> GetByIdAsync(int id) =>
        await db.Uczniowie.FindAsync(id);

    public Task<Uczen?> GetAsync(string fname, string lname) =>
        db.Uczniowie.FirstOrDefaultAsync(u => u.Name == fname && u.Surname == lname);

    public Task<List<Uczen>> GetAllAsync() => db.Uczniowie.ToListAsync();

    public Task<List<Uczen>> GetByStudyLevelAsync(PoziomNauczania level) =>
        db.Uczniowie.Where(u => u.PoziomNauczania == level).ToListAsync();

    public Task SaveAsync() => db.SaveChangesAsync();
}