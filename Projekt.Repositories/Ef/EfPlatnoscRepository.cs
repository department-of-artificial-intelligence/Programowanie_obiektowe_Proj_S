using Microsoft.EntityFrameworkCore;
using Projekt.Models;
using Projekt.Repositories.Data;
using Projekt.Repositories.Interfaces;

namespace Projekt.Repositories.Ef;

public class EfPlatnoscRepository(AppDbContext db) : IPlatnoscRepository
{
    public async Task AddPaymentAsync(Platnosc payment)
    {
        ArgumentNullException.ThrowIfNull(payment);

        db.Platnosci.Add(payment);
        await db.SaveChangesAsync();
    }

    public async Task<Platnosc?> GetPaymentByIdAsync(int id) =>
        await db.Platnosci.FindAsync(id);

    public Task<List<Platnosc>> GetAllPaymentsAsync() =>
        db.Platnosci.ToListAsync();

    public Task<List<Platnosc>> GetPaymentsByLessonIdAsync(int lekcjaId) =>
        db.Platnosci.Where(p => p.LessonId == lekcjaId).ToListAsync();

    public async Task<bool> UpdatePaymentAsync(Platnosc payment)
    {
        if (payment == null) return false;

        var existing = await db.Platnosci.FindAsync(payment.Id);
        if (existing == null) return false;

        db.Entry(existing).CurrentValues.SetValues(payment);
        await db.SaveChangesAsync();
        return true;
    }
}