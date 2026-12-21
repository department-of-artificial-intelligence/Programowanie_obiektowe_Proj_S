using Microsoft.EntityFrameworkCore;
using Project.DAL.Data;
using Project.DTO.Extensions;
using Project.DTO.Wallet;
using Project.Model.Entities;

namespace Project.Logic.Services
{
    public sealed class WalletApplicationService
    {
        private readonly ApplicationDbContext _context;

        public WalletApplicationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<WalletDto?> GetByUserIdAsync(Guid userId)
        {
            var user = await _context.Users
                .Include(user => user.Wallet)
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.UserId == userId);

            return user?.Wallet.ToDto();
        }

        public async Task<List<WalletTransactionDto>?> GetTransactionsAsync(Guid userId)
        {
            var user = await _context.Users
                .Include(user => user.Wallet)
                    .ThenInclude(wallet => wallet.Transactions)
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.UserId == userId);

            if (user == null)
                return null;

            return user.Wallet.Transactions
                .OrderBy(transaction => transaction.CreatedAt)
                .Select(transaction => transaction.ToDto())
                .ToList();
        }

        public async Task<WalletDto> DepositAsync(WalletOperationDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var user = await LoadUserForUpdateAsync(dto.UserId);

            user.Wallet.Deposit(dto.Amount);

            await _context.SaveChangesAsync();

            return user.Wallet.ToDto();
        }

        public async Task<bool> WithdrawAsync(WalletOperationDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var user = await LoadUserForUpdateAsync(dto.UserId);

            if (!user.Wallet.Withdraw(dto.Amount))
                return false;

            await _context.SaveChangesAsync();

            return true;
        }

        private async Task<User> LoadUserForUpdateAsync(Guid userId)
        {
            var user = await _context.Users
                .Include(user => user.Wallet)
                    .ThenInclude(wallet => wallet.Transactions)
                .FirstOrDefaultAsync(user => user.UserId == userId);

            if (user == null)
                throw new InvalidOperationException("User not found.");

            return user;
        }
    }
}
