using Project.Model.Enums;

namespace Project.Model.Entities
{
    public sealed class WalletTransaction
    {
        public Guid TransactionId { get; private set; } = Guid.NewGuid();
        public Guid WalletId { get; private set; }
        public TransactionType Type { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        public WalletTransaction() { }

        public WalletTransaction(TransactionType type, decimal amount, Guid walletId)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "The amount must be greater than 0.");
            if (!Enum.IsDefined(type))
                throw new ArgumentException("Invalid transaction type.");
            if (walletId == Guid.Empty)
                throw new ArgumentException("Invalid wallet ID.", nameof(walletId));

            Type = type;
            Amount = amount;
            WalletId = walletId;
        }
    }
}
