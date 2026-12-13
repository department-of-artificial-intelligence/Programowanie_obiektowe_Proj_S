using Gemini.DTO;

namespace Gemini.UI
{
    public class AppSession
    {
        public UserDto CurrentUser { get; set; } = new();
        public PharmacyDto? CurrentPharmacy { get; set; }

        public bool IsAdmin =>
            CurrentUser.RoleName.Equals("Admin", StringComparison.OrdinalIgnoreCase);
    }
}