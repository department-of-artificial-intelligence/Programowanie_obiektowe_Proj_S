namespace Exchange.DTO.DTOs;

public class CreateBuyTransactionDto {
    public required int BranchId { get; set; }
    public required int EmployeeId { get; set; }
    public required string CurrencyCode { get; set; }

    // Ile waluty obcej klient oddaje kantorowi
    public required decimal Amount { get; set; }

    public int? CustomerId { get; set; }
}

