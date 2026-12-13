namespace Projekt.Services.Platnosc;
using Projekt.Models.Enums;
using Projekt.Models;

public interface IPlatnoscService
{
    Task<bool> CreatePaymentAsync(Platnosc payment);

    Task<bool> EditPaymentMethodAsync(Platnosc payment, TypPlatnosci paymentMethod);
    Task<bool> EditPaymentStatusAsync(Platnosc payment, StatusPlatnosci status);

    Task<Platnosc?> GetPaymentByIdAsync(int id);
    Task<List<Platnosc>> GetPaymentsByLessonIdAsync(int lekcjaId);

    Task<decimal> GetTotalPaidAsync(int lekcjaId);
    Task<decimal> GetRemainingAmountAsync(int lekcjaId);
    Task<bool> IsLessonPaidAsync(int lekcjaId);
}