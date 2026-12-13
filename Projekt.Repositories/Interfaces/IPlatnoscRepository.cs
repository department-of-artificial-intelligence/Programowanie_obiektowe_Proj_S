using Projekt.Models;

namespace Projekt.Repositories.Interfaces;

public interface IPlatnoscRepository
{
    Task AddPaymentAsync(Platnosc payment);
    Task<Platnosc?> GetPaymentByIdAsync(int id);
    Task<List<Platnosc>> GetAllPaymentsAsync();
    Task<List<Platnosc>> GetPaymentsByLessonIdAsync(int lekcjaId);
    Task<bool> UpdatePaymentAsync(Platnosc payment);
}