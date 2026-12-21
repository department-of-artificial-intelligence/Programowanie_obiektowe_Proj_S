using Project.Model.Entities;

namespace Project.Model.Interfaces
{
    public interface IWallet
    {
        Guid WalletId { get; }
        decimal Balance { get; }
        IReadOnlyCollection<WalletTransaction> Transactions { get; }

        void Deposit(decimal amount);
        bool Withdraw(decimal amount);
        bool PayForCharging(decimal amount);
    }
}
