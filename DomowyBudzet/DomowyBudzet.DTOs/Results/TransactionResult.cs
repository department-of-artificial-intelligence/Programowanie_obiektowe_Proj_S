using DomowyBudzet.Model.DataModels;

namespace DomowyBudzet.DTO.Results;

public class TransactionResult {
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public int CategoryId { get; set; }
    public CategoryType Category { get; set; }

    public override string ToString() {
        return $"[{Id}] {Amount:F2} zł | Category: {Category} (ID: {CategoryId}) | Type: {Type}";
    }
}
