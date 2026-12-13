using Exchange.Model.DataModels;

namespace Exchange.Services.Interfaces;

public interface ITransactionHistory {
    IReadOnlyList<Transaction> Transactions { get; }
}
