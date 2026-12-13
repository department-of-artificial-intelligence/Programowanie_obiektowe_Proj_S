using Services.DTO.Users;

namespace Services.Interfaces
{
    public interface IAuthService
    {
        UserDto? CurrentUser { get; }
        Task LoginAsync(string login, string password);
        Task RegisterAsync(string login, string firstName, string email, string password);
        void Logout();
        UserDto SignedIn();
        void RequireAdmin();
    }
}
