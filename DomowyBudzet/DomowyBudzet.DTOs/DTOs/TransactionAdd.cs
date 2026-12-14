using DomowyBudzet.Model.DataModels;

namespace DomowyBudzet.DTO.DTOs;

public class TransactionAdd {
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public int CategoryId { get; set; }
}
