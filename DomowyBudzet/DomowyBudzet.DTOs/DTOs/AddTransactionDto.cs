using DomowyBudzet.Model.DataModels;

namespace DomowyBudzet.DTO.DTOs;

public class AddTransactionDto{
    public decimal Amount { get; set; }
    public CategoryType Category { get; set; }
    public TransactionType Type { get; set; }
}
