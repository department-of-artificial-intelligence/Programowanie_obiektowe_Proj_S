using DomowyBudzet.Model.DataModels;

namespace DomowyBudzet.DTO.DTOs;

public class TransactionUpdate {
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; } = TransactionType.Expense;
    public int CategoryId { get; set; }
}
