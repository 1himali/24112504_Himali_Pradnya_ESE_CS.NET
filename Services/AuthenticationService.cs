using System;
using System.Collections.Generic;
using System.Text;
using _24112504_Himali_Pradnya_ESE_CS.NET.Models;

namespace _24112504_Himali_Pradnya_ESE_CS.NET.Services
{
    /// <summary>
    /// Handles user authentication and authorization
    /// </summary>
    public class AuthenticationService
    {
        // Mock user database - In production, use actual database
        private static List<UserModel> users = new List<UserModel>
        {
            new UserModel { UserId = 1, Username = "security", Password = "1234", Role = "SecurityCabin", Email = "security@campus.edu", IsActive = true },
            new UserModel { UserId = 2, Username = "lostfound", Password = "1234", Role = "LostAndFoundOffice", Email = "lostfound@campus.edu", IsActive = true }
        };

        /// <summary>
        /// Authenticates a user with username and password
        /// </summary>
        public static UserModel Authenticate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            var user = users.Find(u => u.Username == username && u.Password == password && u.IsActive);
            return user;
        }

        /// <summary>
        /// Validates user credentials
        /// </summary>
        public static bool ValidateCredentials(string username, string password)
        {
            return !string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password) && username.Length >= 3 && password.Length >= 4;
        }
    }
}
