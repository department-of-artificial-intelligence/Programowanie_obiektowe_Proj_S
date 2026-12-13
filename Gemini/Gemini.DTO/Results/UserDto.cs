namespace Gemini.DTO
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public int? PharmacyId { get; set; }
        public string PharmacyName { get; set; } = "Wszystkie oddziały";
        public bool IsActive { get; set; }
    }
}