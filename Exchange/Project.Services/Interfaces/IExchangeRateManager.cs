using Exchange.DTO.DTOs;
using Exchange.DTO.Results;

namespace Exchange.Services.Interfaces;

public interface IExchangeRateManager {
    ExchangeRateDto SetRate(CreateExchangeRateDto dto);
}
