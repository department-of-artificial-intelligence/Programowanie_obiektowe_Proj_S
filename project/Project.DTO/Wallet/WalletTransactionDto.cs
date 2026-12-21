namespace Project.DTO.Wallet
{
    public class WalletTransactionDto
    {
        public Guid TransactionId { get; set; }

        public string Type { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}