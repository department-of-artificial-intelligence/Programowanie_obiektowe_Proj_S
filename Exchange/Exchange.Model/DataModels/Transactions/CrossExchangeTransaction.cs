using Exchange.Model.Enums;

namespace Exchange.Model.DataModels;

public class CrossExchangeTransaction : Transaction {
    // ----- Druga waluta (tylko wymiana) -----

    // Waluta, która DOSTAJE klient
    public Currency CrossTargetCurrency { get; set; } = null!;

    // Ile dostaje klient / wydaje kantor
    public decimal CrossTargetAmount { get; set; }

    public override TransactionType Type => TransactionType.CrossExchange;

    public override string Describe() => $"Wymiana {ForeignAmount} {ForeignCurrency.Code} na {CrossTargetAmount} {CrossTargetCurrency.Code}";
}
