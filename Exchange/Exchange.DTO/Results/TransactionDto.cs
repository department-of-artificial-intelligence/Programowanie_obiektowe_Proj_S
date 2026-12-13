using Exchange.Model.Enums;

namespace Exchange.DTO.Results;

public class TransactionDto {
    public int Id { get; set; }
    public TransactionType Type { get; set; }
    public string Description { get; set; } = string.Empty;
    public string ReceiptNumber { get; set; } = string.Empty;
    public DateTime Date { get; set; }

    public string ForeignCurrencyCode { get; set; } = string.Empty;
    public decimal ForeignAmount { get; set; }

    // Tylko dla wymiany walut, przy kupnie i sprzedaży null
    public string? CrossTargetCurrencyCode { get; set; }
    public decimal? CrossTargetAmount { get; set; }

    public decimal AppliedRate { get; set; }
    public decimal ValueInPln { get; set; }

    public int BranchId { get; set; }
    public string BranchCity { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public int? CustomerId { get; set; }
}
