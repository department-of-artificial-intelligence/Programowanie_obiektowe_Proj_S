using Microsoft.EntityFrameworkCore;
using Project.DAL.Data;
using Project.DTO.Extensions;
using Project.DTO.User;
using Project.Logic.Interfaces;
using Project.Model.Enums;

namespace Project.Logic.Services
{
    public sealed class UserApplicationService
    {
        private const int MinimumPasswordLength = 8;

        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher _passwordHasher = new Pbkdf2PasswordHasher();

        public UserApplicationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserDto> CreateAsync(CreateUserDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(dto.Password)
                || dto.Password.Length < MinimumPasswordLength)
            {
                throw new ArgumentException(
                    $"Password must contain at least {MinimumPasswordLength} characters.");
            }

            string passwordHash = _passwordHasher.Hash(dto.Password);

            var user = dto.ToEntity(passwordHash);

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return user.ToDto();
        }

        public async Task<UserDto?> GetByIdAsync(Guid userId)
        {
            var user = await _context.Users
                .Include(user => user.Wallet)
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.UserId == userId);

            return user?.ToDto();
        }

        public async Task<List<UserDto>> GetAllAsync()
        {
            var users = await _context.Users
                .AsNoTracking()
                .ToListAsync();

            return users.Select(user => user.ToDto()).ToList();
        }

        public async Task<bool> UpdateAsync(UpdateUserDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var user = await _context.Users
                .FirstOrDefaultAsync(user => user.UserId == dto.UserId);

            if (user == null)
                return false;

            user.UpdateFromDto(dto);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(Guid userId)
        {

            var user = await _context.Users
                .FirstOrDefaultAsync(user => user.UserId == userId);

            if (user == null)
                return false;

            bool hasCars = await _context.Cars
                .AnyAsync(car => car.OwnerId == userId);

            bool hasSessions = await _context.ChargingSessions
                .AnyAsync(session => session.UserId == userId);

            bool hasTransactions = await _context.WalletTransactions
                .AnyAsync(transaction => _context.Wallets.Any(wallet =>
                    wallet.WalletId == transaction.WalletId
                    && wallet.UserId == userId));

            if (hasCars)
                throw new InvalidOperationException(
                    "The user cannot be deleted because they still own cars. Delete their cars first or deactivate the user instead.");

            if (hasSessions)
                throw new InvalidOperationException(
                    "The user cannot be deleted because they have charging session history. Deactivate the user instead.");

            if (hasTransactions)
                throw new InvalidOperationException(
                    "The user cannot be deleted because their wallet has transaction history. Deactivate the user instead.");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeactivateAsync(Guid userId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(user => user.UserId == userId);

            if (user == null)
                return false;

            bool hasActiveSession = await _context.ChargingSessions
                .AnyAsync(session => session.UserId == userId
                    && session.Status == ChargingSessionStatus.Active);

            if (hasActiveSession)
                throw new InvalidOperationException(
                    "The user cannot be deactivated while they have an active charging session.");

            user.Deactivate();
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ActivateAsync(Guid userId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(user => user.UserId == userId);

            if (user == null)
                return false;

            user.Activate();
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
