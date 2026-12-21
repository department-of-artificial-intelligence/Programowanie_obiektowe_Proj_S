using Project.DTO.Extensions;
using Project.Model.Entities;
using Project.Model.Enums;
using Xunit;

namespace Project.Tests.Mappings
{
    public class WalletMappingExtensionsTests
    {
        [Fact]
        public void ToDto_ShouldMapWalletToWalletDto()
        {

            var user = new User("John", "john@example.com", "hash", new Wallet());
            user.Wallet.Deposit(50);


            var dto = user.Wallet.ToDto();

            Assert.Equal(user.Wallet.WalletId, dto.WalletId);
            Assert.Equal(user.UserId, dto.UserId);
            Assert.Equal(50m, dto.Balance);
        }

        [Fact]
        public void ToDto_ShouldMapWalletTransactionToDto()
        {

            var walletId = Guid.NewGuid();
            var transaction = new WalletTransaction(
                TransactionType.ChargingPayment,
                12.5m,
                walletId);


            var dto = transaction.ToDto();


            Assert.Equal(transaction.TransactionId, dto.TransactionId);
            Assert.Equal("ChargingPayment", dto.Type);
            Assert.Equal(12.5m, dto.Amount);
            Assert.Equal(transaction.CreatedAt, dto.CreatedAt);
        }

        [Fact]
        public void ToDto_ShouldThrowWhenWalletIsNull()
        {
            Wallet wallet = null!;

            Assert.Throws<ArgumentNullException>(() => wallet.ToDto());
        }
    }
}
