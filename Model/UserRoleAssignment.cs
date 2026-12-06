using Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class UserRoleAssignment
    {
        public int UserId { get; set; }
        public UserRole Role { get; set; }
        public User User { get; set; } = null!;
    }
}
