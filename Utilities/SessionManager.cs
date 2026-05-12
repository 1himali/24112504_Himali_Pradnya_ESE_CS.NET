using System;
using System.Collections.Generic;
using System.Text;
using _24112504_Himali_Pradnya_ESE_CS.NET.Models;

namespace _24112504_Himali_Pradnya_ESE_CS.NET.Utilities
{
    /// <summary>
    /// Manages user session information throughout the application
    /// </summary>
    public static class SessionManager
    {
        public static UserModel CurrentUser { get; set; }
        public static bool IsLoggedIn { get; set; }
        public static DateTime LoginTime { get; set; }

        /// <summary>
        /// Initializes a user session
        /// </summary>
        public static void InitializeSession(UserModel user)
        {
            CurrentUser = user;
            IsLoggedIn = true;
            LoginTime = DateTime.Now;
        }

        /// <summary>
        /// Ends the current user session
        /// </summary>
        public static void EndSession()
        {
            CurrentUser = null;
            IsLoggedIn = false;
        }

        /// <summary>
        /// Gets the current user's role
        /// </summary>
        public static string GetUserRole()
        {
            return CurrentUser?.Role ?? "Unknown";
        }

        /// <summary>
        /// Gets the current username
        /// </summary>
        public static string GetUsername()
        {
            return CurrentUser?.Username ?? "Not Logged In";
        }

        /// <summary>
        /// Checks if current user is from SecurityCabin
        /// </summary>
        public static bool IsSecurityCabinUser()
        {
            return CurrentUser?.Role == "SecurityCabin";
        }

        /// <summary>
        /// Checks if current user is from LostAndFoundOffice
        /// </summary>
        public static bool IsLostAndFoundOfficeUser()
        {
            return CurrentUser?.Role == "LostAndFoundOffice";
        }
    }
}
