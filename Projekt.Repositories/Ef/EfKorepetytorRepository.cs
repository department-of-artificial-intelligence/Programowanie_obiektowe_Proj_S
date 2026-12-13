using Microsoft.EntityFrameworkCore;
using Projekt.Models;
using Projekt.Repositories.Data;
using Projekt.Repositories.Interfaces;

namespace Projekt.Repositories.Ef;

public class EfKorepetytorRepository(AppDbContext db) : IKorepetytorRepository
{
    private IQueryable<Korepetytor> Tutors =>
        db.Korepetytorzy.Include(k => k.Przedmiot);

    public async Task<bool> AddAsync(Korepetytor tutor)
    {
        if (tutor == null) return false;

        // Attach inserts the new tutor without re-inserting an existing Przedmiot
        db.Attach(tutor);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Korepetytor tutor) =>
        tutor != null && await DeleteAsync(tutor.Id);

    public async Task<bool> DeleteAsync(int id)
    {
        var tutor = await db.Korepetytorzy.FindAsync(id);
        if (tutor == null) return false;

        // A tutor with lessons can't be deleted (DeleteBehavior.Restrict)
        if (await db.Lekcje.AnyAsync(l => l.Tutor.Id == id)) return false;

        db.Korepetytorzy.Remove(tutor);
        await db.SaveChangesAsync();
        return true;
    }

    public Task<Korepetytor?> GetByIdAsync(int id) =>
        Tutors.FirstOrDefaultAsync(k => k.Id == id);

    public Task<List<Korepetytor>> GetAllAsync() => Tutors.ToListAsync();

    public Task SaveAsync() => db.SaveChangesAsync();
}