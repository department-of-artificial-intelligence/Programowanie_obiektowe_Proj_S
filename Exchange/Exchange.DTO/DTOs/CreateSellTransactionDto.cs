namespace Exchange.DTO.DTOs;

public class CreateSellTransactionDto {
    public required int BranchId { get; set; }
    public required int EmployeeId { get; set; }
    public required string CurrencyCode { get; set; }

    // Ile waluty obcej klient dostaje od kantoru
    public required decimal Amount { get; set; }

    public int? CustomerId { get; set; }
}

