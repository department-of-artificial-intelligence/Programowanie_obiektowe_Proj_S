namespace Project.DTO.Wallet
{
    // Input for deposit and withdraw operations on a user's wallet.
    public class WalletOperationDto
    {
        public Guid UserId { get; set; }

        public decimal Amount { get; set; }
    }
}
