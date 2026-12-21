using Project.DTO.User;
using Project.Logic.Services;
using Project.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Project.DAL.Data;
using Project.Tests.Helpers;
using Xunit;

namespace Project.Tests.Services
{
    public class UserApplicationServiceTests
    {
        private readonly ApplicationDbContext _context = TestDatabase.CreateContext();
        private readonly UserApplicationService _service;

        public UserApplicationServiceTests()
        {
            _service = new UserApplicationService(_context);
        }

        private static CreateUserDto ValidDto() => new()
        {
            Name = "John",
            Email = "john@example.com",
            Password = "StrongPassword123"
        };

        [Fact]
        public async Task CreateAsync_ShouldReturnDtoAndPersistUserWithHashedPassword()
        {
            // Act
            UserDto result = await _service.CreateAsync(ValidDto());

            // Assert
            Assert.NotEqual(Guid.Empty, result.UserId);
            Assert.Equal("John", result.Name);
            Assert.Equal("john@example.com", result.Email);

            var stored = await _context.Users
                .Include(user => user.Wallet)
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.UserId == result.UserId);
            Assert.NotNull(stored);
            Assert.NotNull(stored.Wallet);
        }

        [Fact]
        public async Task CreateAsync_ShouldRejectShortPassword()
        {
            var dto = ValidDto();
            dto.Password = "short";

            await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(dto));
            Assert.Empty(await _context.Users.ToListAsync());
        }

        [Fact]
        public async Task CreateAsync_ShouldThrowForNullDto()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(() => _service.CreateAsync(null!));
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNullWhenUserDoesNotExist()
        {
            Assert.Null(await _service.GetByIdAsync(Guid.NewGuid()));
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllUsersAsDtos()
        {
            await _service.CreateAsync(ValidDto());

            var second = ValidDto();
            second.Name = "Peter";
            second.Email = "peter@example.com";
            await _service.CreateAsync(second);

            List<UserDto> result = await _service.GetAllAsync();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateProfileAndSave()
        {
            var created = await _service.CreateAsync(ValidDto());

            bool updated = await _service.UpdateAsync(new UpdateUserDto
            {
                UserId = created.UserId,
                Name = "Johnny",
                Email = "johnny@example.com"
            });

            var reloaded = await _service.GetByIdAsync(created.UserId);

            Assert.True(updated);
            Assert.NotNull(reloaded);
            Assert.Equal("Johnny", reloaded.Name);
            Assert.Equal("johnny@example.com", reloaded.Email);
        }

        [Fact]
        public async Task UpdateAsync_ShouldReturnFalseWhenUserDoesNotExist()
        {
            bool updated = await _service.UpdateAsync(new UpdateUserDto
            {
                UserId = Guid.NewGuid(),
                Name = "Johnny",
                Email = "johnny@example.com"
            });

            Assert.False(updated);
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteExistingUser()
        {
            var created = await _service.CreateAsync(ValidDto());

            Assert.True(await _service.DeleteAsync(created.UserId));
            Assert.Null(await _service.GetByIdAsync(created.UserId));
            Assert.False(await _service.DeleteAsync(created.UserId));
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrowWhenUserOwnsCars()
        {
            var created = await _service.CreateAsync(ValidDto());
            _context.Cars.Add(new Car(created.UserId, "Tesla", "Model 3", 75));
            await _context.SaveChangesAsync();

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.DeleteAsync(created.UserId));
            Assert.Contains("own cars", ex.Message);
            Assert.NotNull(await _service.GetByIdAsync(created.UserId));
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrowWhenUserHasSessions()
        {
            var created = await _service.CreateAsync(ValidDto());
            _context.ChargingSessions.Add(
                new ChargingSession(created.UserId, Guid.NewGuid(), Guid.NewGuid()));
            await _context.SaveChangesAsync();

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.DeleteAsync(created.UserId));
            Assert.Contains("charging session history", ex.Message);
            Assert.NotNull(await _service.GetByIdAsync(created.UserId));
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrowWhenUserHasWalletTransactions()
        {
            var created = await _service.CreateAsync(ValidDto());
            var user = await _context.Users
                .Include(u => u.Wallet)
                    .ThenInclude(w => w.Transactions)
                .FirstAsync(u => u.UserId == created.UserId);
            user.Wallet.Deposit(50);
            await _context.SaveChangesAsync();

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.DeleteAsync(created.UserId));
            Assert.Contains("transaction history", ex.Message);
            Assert.NotNull(await _service.GetByIdAsync(created.UserId));
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateActiveUser()
        {
            var created = await _service.CreateAsync(ValidDto());

            Assert.True(created.IsActive);
        }

        [Fact]
        public async Task DeactivateAsync_ShouldMarkUserInactiveAndActivateShouldRestoreIt()
        {
            var created = await _service.CreateAsync(ValidDto());

            Assert.True(await _service.DeactivateAsync(created.UserId));
            Assert.False((await _service.GetByIdAsync(created.UserId))!.IsActive);

            Assert.True(await _service.ActivateAsync(created.UserId));
            Assert.True((await _service.GetByIdAsync(created.UserId))!.IsActive);
        }

        [Fact]
        public async Task DeactivateAsync_ShouldReturnFalseForUnknownUser()
        {
            Assert.False(await _service.DeactivateAsync(Guid.NewGuid()));
            Assert.False(await _service.ActivateAsync(Guid.NewGuid()));
        }

        [Fact]
        public async Task DeactivateAsync_ShouldThrowWhenUserHasActiveSession()
        {
            var created = await _service.CreateAsync(ValidDto());
            _context.ChargingSessions.Add(
                new ChargingSession(created.UserId, Guid.NewGuid(), Guid.NewGuid()));
            await _context.SaveChangesAsync();

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.DeactivateAsync(created.UserId));
            Assert.Contains("active charging session", ex.Message);
        }
    }
}
