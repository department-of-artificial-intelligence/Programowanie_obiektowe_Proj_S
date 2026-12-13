using System.Net.Mail;
using DAL;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Model;
using Model.Enums;
using Services.DTO.Users;
using Services.Exceptions;
using Services.Interfaces;

namespace Services.Services
{
    public class AuthService : IAuthService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthService(IDbContextFactory<AppDbContext> contextFactory, IPasswordHasher<User> passwordHasher)
        {
            _contextFactory = contextFactory;
            _passwordHasher = passwordHasher;
        }

        public UserDto? CurrentUser { get; private set; }

        public async Task LoginAsync(string login, string password)
        {
            Logout();
            await using var context = await _contextFactory.CreateDbContextAsync();
            var user = await context.Users.SingleOrDefaultAsync(u => u.Username == login.Trim());
            if (user == null || _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password)
                == PasswordVerificationResult.Failed)
            {
                throw new BusinessException("Niepoprawny login lub hasło.");
            }

            var roles = await context.UserRoles.Where(r => r.UserId == user.Id).Select(r => r.Role).ToListAsync();
            CurrentUser = new UserDto(user.Id, user.Username, user.FirstName,
                roles.Contains(UserRole.Reviewer), roles.Contains(UserRole.Administrator));
        }

        public async Task RegisterAsync(string login, string firstName, string email, string password)
        {
            login = login.Trim();
            email = email.Trim();
            firstName = firstName.Trim();
            if (login.Length < 3 || login.Length > 40 || login.Any(c => !char.IsLetterOrDigit(c) && !"._-".Contains(c)))
            {
                throw new BusinessException("Login musi mieć 3–40 znaków. Użyj liter, cyfr, kropki, myślnika lub podkreślenia.");
            }

            if (firstName.Length < 1 || firstName.Length > 80 || firstName.Any(char.IsControl))
            {
                throw new BusinessException("Podaj imię (do 80 znaków).");
            }

            if (email.Length > 254 || !MailAddress.TryCreate(email, out var address) || address.Address != email)
            {
                throw new BusinessException("Nieprawidłowy adres e-mail.");
            }

            if (password.Length < 8 || password.Length > 128 || string.IsNullOrWhiteSpace(password))
            {
                throw new BusinessException("Hasło musi mieć od 8 do 128 znaków.");
            }

            await using var context = await _contextFactory.CreateDbContextAsync();
            await using var transaction = await context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            if (await context.Users.AnyAsync(u => u.Username == login || u.Email == email))
            {
                throw new BusinessException("Login lub adres e-mail jest już zajęty.");
            }

            var user = new User
            {
                Username = login,
                FirstName = firstName,
                Email = email,
                PasswordHash = ""
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, password);
            context.UserRoles.Add(new UserRoleAssignment
            {
                User = user,
                Role = UserRole.Standard
            });
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            CurrentUser = new UserDto(user.Id, user.Username, user.FirstName, false, false);
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        public UserDto SignedIn()
        {
            if (CurrentUser == null)
            {
                throw new BusinessException("Zaloguj się, aby wykonać tę operację.");
            }

            return CurrentUser;
        }

        public void RequireAdmin()
        {
            if (!SignedIn().IsAdmin)
            {
                throw new BusinessException("Ta opcja wymaga uprawnień administratora.");
            }
        }
    }
}
