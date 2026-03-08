using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management.Class
{
    public class Users
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string Role { get; set; }
        public DateTime CreateDate { get; set; }

        // Default Constructor
        public Users()
        {
            CreateDate = DateTime.Now;
        }

        public Users(int userId, string fullName, string userName, string email, string password, string confirmPassword, string role, DateTime createDate)
        {
            UserId = userId;
            FullName = fullName;
            UserName = userName;
            Email = email;
            Password = password;
            ConfirmPassword = confirmPassword;
            Role = role;
            CreateDate = createDate;
        }
    }
}
