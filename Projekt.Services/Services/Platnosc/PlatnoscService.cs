using Projekt.Models.Enums;
using Projekt.Repositories.Interfaces;
namespace Projekt.Services.Platnosc;
using Projekt.Models;

public class PlatnoscService : IPlatnoscService
{
    private readonly IPlatnoscRepository _platnoscRepository;
    private readonly ILekcjaRepository _lekcjaRepository;

    public PlatnoscService(
        IPlatnoscRepository platnoscRepository,
        ILekcjaRepository lekcjaRepository)
    {
        _platnoscRepository = platnoscRepository;
        _lekcjaRepository = lekcjaRepository;
    }

    public async Task<bool> CreatePaymentAsync(Platnosc payment)
    {
        if (payment == null)
            return false;

        var lekcja = await _lekcjaRepository.GetByIdAsync(payment.LessonId);

        if (lekcja == null)
            return false;

        if (payment.Amount <= 0)
            return false;

        decimal remaining = await GetRemainingAmountAsync(payment.LessonId);

        if (payment.Amount > remaining)
            return false;

        await _platnoscRepository.AddPaymentAsync(payment);

        return true;
    }

    public async Task<bool> EditPaymentMethodAsync(
        Platnosc payment,
        TypPlatnosci paymentMethod)
    {
        if (payment == null)
            return false;

        if (payment.Status == StatusPlatnosci.Zrealizowana)
            return false;

        payment.Type = paymentMethod;

        return await _platnoscRepository.UpdatePaymentAsync(payment);
    }

    public async Task<bool> EditPaymentStatusAsync(
        Platnosc payment,
        StatusPlatnosci status)
    {
        if (payment == null)
            return false;

        if (payment.Status == StatusPlatnosci.Zrealizowana)
            return false;

        payment.Status = status;

        return await _platnoscRepository.UpdatePaymentAsync(payment);
    }

    public Task<Platnosc?> GetPaymentByIdAsync(int id) =>
        _platnoscRepository.GetPaymentByIdAsync(id);

    public Task<List<Platnosc>> GetPaymentsByLessonIdAsync(int lekcjaId) =>
        _platnoscRepository.GetPaymentsByLessonIdAsync(lekcjaId);

    public async Task<decimal> GetTotalPaidAsync(int lekcjaId)
    {
        var payments = await GetPaymentsByLessonIdAsync(lekcjaId);

        return payments
            .Where(p => p.Status == StatusPlatnosci.Zrealizowana)
            .Sum(p => p.Amount);
    }

    public async Task<decimal> GetRemainingAmountAsync(int lekcjaId)
    {
        var lekcja = await _lekcjaRepository.GetByIdAsync(lekcjaId);

        if (lekcja == null)
            return 0;

        return Math.Max(0, lekcja.Cost - await GetTotalPaidAsync(lekcjaId));
    }

    public async Task<bool> IsLessonPaidAsync(int lekcjaId)
    {
        var lekcja = await _lekcjaRepository.GetByIdAsync(lekcjaId);

        if (lekcja == null)
            return false;

        return await GetRemainingAmountAsync(lekcjaId) == 0;
    }
}