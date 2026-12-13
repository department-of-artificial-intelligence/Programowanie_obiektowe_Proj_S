namespace Exchange.DTO.DTOs;

public class CreateExchangeRateDto {
    public required string CurrencyCode { get; set; }
    public required decimal BuyRate { get; set; }
    public required decimal SellRate { get; set; }
}
