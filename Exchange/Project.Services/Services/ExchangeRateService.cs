using Exchange.Model.DataModels;
using Exchange.Services.Interfaces;
using Exchange.DAL;
using Microsoft.EntityFrameworkCore;
using Exchange.DTO.DTOs;
using Exchange.DTO.Results;
using Exchange.Services.Mapping;

namespace Exchange.Services;

public class ExchangeRateService : IExchangeRateProvider, IExchangeRateManager{
    private readonly AppDbContext _context;

    public ExchangeRateService(AppDbContext context) {
        _context = context;
    }

    public ExchangeRate GetActiveRate(string currencyCode) =>
        _context.Rates
        .Include(r => r.Currency)
        .SingleOrDefault(r => r.Currency.Code == currencyCode && r.IsActive)
        ?? throw new InvalidOperationException($"Brak aktywnego kursu dla waluty {currencyCode}.");

    public ExchangeRateDto SetRate(CreateExchangeRateDto dto) {
        if (dto.BuyRate <= 0 || dto.SellRate <= 0)
            throw new ArgumentException("Kursy muszą być dodatnie.");
        if (dto.BuyRate > dto.SellRate)
            throw new ArgumentException("Kurs kupna nie moze być większy niż kurs sprzedaży.");


        var current = GetActiveRate(dto.CurrencyCode);
        current.IsActive = false;

        var newRate = new ExchangeRate {
            Currency = current.Currency,
            BuyRate = dto.BuyRate,
            SellRate = dto.SellRate,
            EffectiveDate = DateTime.Now,
            IsActive = true
        };

        _context.Rates.Add(newRate);
        _context.SaveChanges();
        return newRate.ToDto();
    }
}
