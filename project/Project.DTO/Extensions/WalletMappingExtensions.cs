
namespace Project.DTO.Extensions
{
    using Project.DTO.Wallet;
    using Project.Model.Entities;

    public static class WalletMappingExtensions
    {
        public static WalletDto ToDto(this Wallet wallet)
        {
            ArgumentNullException.ThrowIfNull(wallet);

            return new WalletDto
            {
                WalletId = wallet.WalletId,
                UserId = wallet.UserId,
                Balance = wallet.Balance
            };
        }

        public static WalletTransactionDto ToDto(
            this WalletTransaction transaction)
        {
            ArgumentNullException.ThrowIfNull(transaction);

            return new WalletTransactionDto
            {
                TransactionId = transaction.TransactionId,
                Type = transaction.Type.ToString(),
                Amount = transaction.Amount,
                CreatedAt = transaction.CreatedAt
            };
        }
    }
}
