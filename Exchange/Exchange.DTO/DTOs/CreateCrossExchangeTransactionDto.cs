namespace Exchange.DTO.DTOs;

public class CreateCrossExchangeTransactionDto {
    public required int BranchId { get; set; }
    public required int EmployeeId { get; set; }

    // Waluta, którą oddaje klient
    public required string FromCurrencyCode { get; set; }

    // Waluta, którą dostaje klient
    public required string ToCurrencyCode { get; set; }

    // Kwota w walucie FromCurrencyCode
    public required decimal AmountFrom { get; set; }

    public int? CustomerId { get; set; }
}