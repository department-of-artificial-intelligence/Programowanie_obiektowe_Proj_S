namespace Exchange.DTO.Results;

public class ExchangeRateDto {
    public int Id { get; set; }
    public string CurrencyCode { get; set; } = string.Empty;
    public decimal BuyRate { get; set; }
    public decimal SellRate { get; set; }
    public DateTime EffectiveDate { get; set; }
    public bool IsActive { get; set; }
}
