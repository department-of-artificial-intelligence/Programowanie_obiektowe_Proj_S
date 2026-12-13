using Projekt.Models;
using Projekt.Repositories.Data;

namespace Projekt.Services.Korepetytor;

public class KorepetytorService(AppDbContext db) : IKorepetytorService
{
    public async Task<bool> AddDateAsync(int tutorId, TerminDostepnosci date)
    {
        var tutor = await db.Korepetytorzy.FindAsync(tutorId);
        if(tutor is null) return false;

        tutor.AvailableDates.Add(date);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveDateAsync(int tutorId, TerminDostepnosci date)
    {
        var tutor = await db.Korepetytorzy.FindAsync(tutorId);
        var existing = tutor?.AvailableDates.FirstOrDefault(d => d.Day == date.Day && d.From == date.From && d.To == date.To);
        if(existing is null) return false;

        tutor!.AvailableDates.Remove(existing);
        await db.SaveChangesAsync();
        return true;
    }
}