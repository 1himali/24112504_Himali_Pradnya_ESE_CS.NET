using System;
using System.Collections.Generic;
using System.Text;

namespace _24112504_Himali_Pradnya_ESE_CS.NET.Models
{
    /// <summary>
    /// Represents a system user with role-based access
    /// </summary>
    public class UserModel
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // SecurityCabin or LostAndFoundOffice
        public string Email { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        public UserModel()
        {
            IsActive = true;
            CreatedDate = DateTime.Now;
        }
    }
}
