using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace attendancemanagementsystem
{
    internal class User
    {
        public class User
        {
            public string Username { get; set; }
            public string Password { get; set; }
            public string Email { get; set; }
            public string Role { get; set; }

            public User(string username, string password, string email, string role)
            {
                Username = username;
                Password = password;
                Email = email;
                Role = role;
            }

            public bool IsValidEmail()
            {
                try
                {
                    var addr = new MailAddress(Email);
                    return addr.Address == Email;
                }
                catch
                {
                    return false;
                }
            }

            public void ResetPassword(string newPassword)
            {
                Password = newPassword;
            }
        }

    }
}
