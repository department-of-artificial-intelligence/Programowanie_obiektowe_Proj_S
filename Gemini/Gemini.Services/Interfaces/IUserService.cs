using Gemini.DTO;

namespace Gemini.Services
{
    public interface IUserService
    {
        UserDto GetOrCreateDefaultAdmin();
        List<UserDto> GetAllUsers();
        List<UserDto> GetAllCashiers();
        UserDto? GetById(int id);
        void AddCashier(CreateUserDto dto);
        bool UpdateCashier(int id, CreateUserDto dto);
        bool DeleteCashier(int id);
    }
}