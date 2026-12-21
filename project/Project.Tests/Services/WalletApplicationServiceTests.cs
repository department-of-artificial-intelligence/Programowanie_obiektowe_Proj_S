using Project.DTO.Wallet;
using Project.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Project.DAL.Data;
using Project.Tests.Helpers;
using Project.Logic.Services;
using Xunit;

namespace Project.Tests.Services
{
    public class WalletApplicationServiceTests
    {
        private readonly ApplicationDbContext _context = TestDatabase.CreateContext();
        private readonly WalletApplicationService _service;

        public WalletApplicationServiceTests()
        {
            _service = new WalletApplicationService(_context);
        }

        private async Task<Guid> AddUserAsync()
        {
            var user = new User("John", "john@example.com", "hash", new Wallet());
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user.UserId;
        }

        [Fact]
        public async Task DepositAsync_ShouldIncreaseBalanceAndSave()
        {
            Guid userId = await AddUserAsync();

            WalletDto result = await _service.DepositAsync(
                new WalletOperationDto { UserId = userId, Amount = 100m });

            Assert.Equal(100m, result.Balance);
            Assert.Equal(userId, result.UserId);
        }

        [Fact]
        public async Task DepositAsync_ShouldThrowWhenUserDoesNotExist()
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.DepositAsync(
                    new WalletOperationDto { UserId = Guid.NewGuid(), Amount = 10m }));
        }

        [Fact]
        public async Task DepositAsync_ShouldRejectNonPositiveAmount()
        {
            Guid userId = await AddUserAsync();

            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
                _service.DepositAsync(
                    new WalletOperationDto { UserId = userId, Amount = 0m }));
        }

        [Fact]
        public async Task WithdrawAsync_ShouldReturnTrueAndReduceBalance()
        {
            Guid userId = await AddUserAsync();
            await _service.DepositAsync(
                new WalletOperationDto { UserId = userId, Amount = 100m });

            bool result = await _service.WithdrawAsync(
                new WalletOperationDto { UserId = userId, Amount = 30m });

            var wallet = await _service.GetByUserIdAsync(userId);

            Assert.True(result);
            Assert.NotNull(wallet);
            Assert.Equal(70m, wallet.Balance);
        }

        [Fact]
        public async Task WithdrawAsync_ShouldReturnFalseWhenBalanceIsInsufficient()
        {
            Guid userId = await AddUserAsync();
            await _service.DepositAsync(
                new WalletOperationDto { UserId = userId, Amount = 10m });

            bool result = await _service.WithdrawAsync(
                new WalletOperationDto { UserId = userId, Amount = 30m });

            var wallet = await _service.GetByUserIdAsync(userId);

            Assert.False(result);
            Assert.NotNull(wallet);
            Assert.Equal(10m, wallet.Balance);
        }

        [Fact]
        public async Task GetTransactionsAsync_ShouldReturnTransactionDtos()
        {
            Guid userId = await AddUserAsync();
            await _service.DepositAsync(
                new WalletOperationDto { UserId = userId, Amount = 100m });
            await _service.WithdrawAsync(
                new WalletOperationDto { UserId = userId, Amount = 30m });

            List<WalletTransactionDto>? transactions =
                await _service.GetTransactionsAsync(userId);

            Assert.NotNull(transactions);
            Assert.Equal(2, transactions.Count);
            Assert.Contains(transactions, t => t.Type == "Deposit" && t.Amount == 100m);
            Assert.Contains(transactions, t => t.Type == "Withdraw" && t.Amount == 30m);
        }

        [Fact]
        public async Task GetByUserIdAndGetTransactions_ShouldReturnNullForUnknownUser()
        {
            Assert.Null(await _service.GetByUserIdAsync(Guid.NewGuid()));
            Assert.Null(await _service.GetTransactionsAsync(Guid.NewGuid()));
        }
    }
}
