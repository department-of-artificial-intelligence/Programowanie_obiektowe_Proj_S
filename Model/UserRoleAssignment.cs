using Model.Enums;

namespace Model
{
    public class UserRoleAssignment
    {
        public int UserId { get; set; }
        public UserRole Role { get; set; }
        public User User { get; set; } = null!;
    }
}
