using Exchange.Model.Enums;

namespace Exchange.Model.DataModels;

public class BuyTransaction : Transaction {
    public override TransactionType Type => TransactionType.Buy;

    public override string Describe() => $"Zakup {ForeignAmount} {ForeignCurrency.Code}";
}
