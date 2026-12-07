using DomowyBudzet.Model.DataModels;

namespace DomowyBudzet.DTO.Results;

internal class AddTransactionResult {
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public CategoryType Category { get; set; }
    public TransactionType Type { get; set; }
}
