using Project.Model.Enums;
using Project.Model.Interfaces;

namespace Project.Model.Entities
{
    public sealed class Wallet : IWallet
    {
        private readonly List<WalletTransaction> _transactions = new();

        public Guid WalletId { get; private set; } = Guid.NewGuid();
        public Guid UserId { get; private set; }
        public decimal Balance { get; private set; }

        public IReadOnlyCollection<WalletTransaction> Transactions => _transactions.AsReadOnly();

        public Wallet() { }
        public Wallet(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("Invalid user ID.", nameof(userId));

            UserId = userId;
        }

        public void Deposit(decimal amount)
        {
            ValidateAmount(amount);

            if (amount > decimal.MaxValue - Balance)
                throw new OverflowException("Wallet balance would exceed the maximum allowed value.");

            Balance += amount;
            _transactions.Add(new WalletTransaction(TransactionType.Deposit, amount, WalletId));
        }

        public bool Withdraw(decimal amount)
        {
            ValidateAmount(amount);

            if (Balance < amount)
                return false;

            Balance -= amount;

            _transactions.Add(new WalletTransaction(TransactionType.Withdraw, amount, WalletId));
            return true;
        }

        public bool PayForCharging(decimal amount)
        {
            ValidateAmount(amount);

            if (Balance < amount)
                return false;

            Balance -= amount;

            _transactions.Add(new WalletTransaction(TransactionType.ChargingPayment, amount, WalletId));
            return true;


        }

        internal void AssignToUser(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("Invalid user ID.", nameof(userId));

            if (UserId != Guid.Empty && UserId != userId)
                throw new InvalidOperationException(
                    "Wallet is already assigned to another user.");

            UserId = userId;
        }

        private static void ValidateAmount(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "The amount must be greater than 0.");
        }

    }
}
