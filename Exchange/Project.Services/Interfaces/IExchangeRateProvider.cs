using Exchange.Model.DataModels;

namespace Exchange.Services.Interfaces;

public interface IExchangeRateProvider {
    ExchangeRate GetActiveRate(string currencyCode);
}
