using Exchange.Model.Enums;

namespace Exchange.Model.DataModels;

public class SellTransaction : Transaction {
    public override TransactionType Type => TransactionType.Sell;

    public override string Describe() => $"Sprzedaż {ForeignAmount} {ForeignCurrency.Code}";
}
