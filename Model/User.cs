using System;
using System.Collections.Generic;
using System.Text;
using Model.Enums;
namespace Model
{
    public class User
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string Email { get; set; }
        public  string FirstName { get; set; }
        public required string PasswordHash { get; set; }
    }
}
