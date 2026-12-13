using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Gemini.DAL;
using Gemini.dataModel;
using Gemini.DTO;

namespace Gemini.Services
{
    public class UserService : IUserService
    {
        private readonly PharmacyDbContext _context;

        public UserService(PharmacyDbContext context)
        {
            _context = context;
        }

        public UserDto GetOrCreateDefaultAdmin()
        {
            var adminRole = _context.Roles.FirstOrDefault(r => r.Name == "Admin");
            if (adminRole == null)
            {
                adminRole = new Role { Name = "Admin" };
                _context.Roles.Add(adminRole);
                _context.SaveChanges();
            }

            var admin = _context.Users
                .Include(u => u.Role)
                .Include(u => u.Pharmacy)
                .FirstOrDefault(u => u.RoleId == adminRole.Id && u.IsActive);

            if (admin == null)
            {
                admin = new User
                {
                    Username = "admin",
                    PasswordHash = HashPassword("admin123"),
                    Email = "admin@gemini.pl",
                    RoleId = adminRole.Id,
                    PharmacyId = null,
                    IsActive = true
                };
                _context.Users.Add(admin);
                _context.SaveChanges();
            }

            return new UserDto
            {
                Id = admin.Id,
                Username = admin.Username,
                Email = admin.Email,
                RoleName = admin.Role?.Name ?? "Admin",
                PharmacyId = admin.PharmacyId,
                PharmacyName = admin.Pharmacy?.Name ?? "Wszystkie oddziały",
                IsActive = admin.IsActive
            };
        }

        public List<UserDto> GetAllUsers()
        {
            return _context.Users
                .Where(u => u.IsActive)
                .AsNoTracking()
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    RoleName = u.Role != null ? u.Role.Name : "Brak roli",
                    PharmacyId = u.PharmacyId,
                    PharmacyName = u.Pharmacy != null ? u.Pharmacy.Name : "Wszystkie oddziały",
                    IsActive = u.IsActive
                })
                .ToList();
        }

        public List<UserDto> GetAllCashiers()
        {
            return _context.Users
                .Where(u => u.IsActive && u.Role != null && u.Role.Name == "Cashier")
                .AsNoTracking()
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    RoleName = u.Role!.Name,
                    PharmacyId = u.PharmacyId,
                    PharmacyName = u.Pharmacy != null ? u.Pharmacy.Name : "Nieprzypisana",
                    IsActive = u.IsActive
                })
                .ToList();
        }

        public UserDto? GetById(int id)
        {
            return _context.Users
                .Where(u => u.Id == id && u.IsActive)
                .AsNoTracking()
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    RoleName = u.Role != null ? u.Role.Name : "Brak roli",
                    PharmacyId = u.PharmacyId,
                    PharmacyName = u.Pharmacy != null ? u.Pharmacy.Name : "Wszystkie oddziały",
                    IsActive = u.IsActive
                })
                .FirstOrDefault();
        }

        public void AddCashier(CreateUserDto dto)
        {
            if (_context.Users.Any(u => u.Username == dto.Username))
                throw new InvalidOperationException($"Użytkownik '{dto.Username}' już istnieje.");

            if (!_context.Pharmacies.Any(p => p.Id == dto.PharmacyId))
                throw new InvalidOperationException("Każdy kasjer musi być przypisany do istniejącej apteki.");

            var cashierRole = _context.Roles.FirstOrDefault(r => r.Name == "Cashier");
            if (cashierRole == null)
            {
                cashierRole = new Role { Name = "Cashier" };
                _context.Roles.Add(cashierRole);
                _context.SaveChanges();
            }

            var user = new User
            {
                Username = dto.Username,
                PasswordHash = HashPassword(dto.Password),
                Email = dto.Email,
                RoleId = cashierRole.Id,
                PharmacyId = dto.PharmacyId,
                IsActive = true
            };

            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public bool UpdateCashier(int id, CreateUserDto dto)
        {
            var existing = _context.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Id == id && u.IsActive && u.Role != null && u.Role.Name == "Cashier");

            if (existing == null) return false;

            if (_context.Users.Any(u => u.Username == dto.Username && u.Id != id))
                throw new InvalidOperationException($"Nazwa użytkownika '{dto.Username}' jest już zajęta.");

            if (!_context.Pharmacies.Any(p => p.Id == dto.PharmacyId))
                throw new InvalidOperationException("Nie znaleziono wybranej apteki.");

            existing.Username = dto.Username;
            existing.Email = dto.Email;
            existing.PharmacyId = dto.PharmacyId;

            if (!string.IsNullOrWhiteSpace(dto.Password))
                existing.PasswordHash = HashPassword(dto.Password);

            _context.SaveChanges();
            return true;
        }

        public bool DeleteCashier(int id)
        {
            var existing = _context.Users
                .Include(u => u.Role)
                .Include(u => u.Sales)
                .FirstOrDefault(u => u.Id == id && u.IsActive && u.Role != null && u.Role.Name == "Cashier");

            if (existing == null) return false;

            if (existing.Sales.Any())
                existing.IsActive = false;
            else
                _context.Users.Remove(existing);

            _context.SaveChanges();
            return true;
        }

        private static string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }
    }
}