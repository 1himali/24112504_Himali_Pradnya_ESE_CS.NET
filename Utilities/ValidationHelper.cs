using System;
using System.Collections.Generic;
using System.Text;
using _24112504_Himali_Pradnya_ESE_CS.NET.Services;

namespace _24112504_Himali_Pradnya_ESE_CS.NET.Utilities
{
    /// <summary>
    /// Provides validation utilities for the application
    /// </summary>
    public static class ValidationHelper
    {
        /// <summary>
        /// Validates item name
        /// </summary>
        public static bool IsValidItemName(string itemName)
        {
            return !string.IsNullOrWhiteSpace(itemName) && itemName.Length >= 3;
        }

        /// <summary>
        /// Validates item description
        /// </summary>
        public static bool IsValidDescription(string description)
        {
            return !string.IsNullOrWhiteSpace(description) && description.Length >= 5;
        }

        /// <summary>
        /// Validates owner name
        /// </summary>
        public static bool IsValidOwnerName(string ownerName)
        {
            return !string.IsNullOrWhiteSpace(ownerName) && ownerName.Length >= 3;
        }

        /// <summary>
        /// Validates owner email
        /// </summary>
        public static bool IsValidOwnerEmail(string email)
        {
            return EmailService.IsValidEmail(email);
        }

        /// <summary>
        /// Validates phone number (basic validation)
        /// </summary>
        public static bool IsValidPhoneNumber(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            string digits = System.Text.RegularExpressions.Regex.Replace(phone, "[^0-9]", "");
            return digits.Length >= 10;
        }

        /// <summary>
        /// Validates category
        /// </summary>
        public static bool IsValidCategory(string category)
        {
            var validCategories = new[] { "Electronics", "Books", "Wallet", "ID Card", "Bag", "Accessories", "Keys", "Others" };
            return !string.IsNullOrWhiteSpace(category) && Array.Exists(validCategories, element => element == category);
        }

        /// <summary>
        /// Validates storage location
        /// </summary>
        public static bool IsValidStorageLocation(string location)
        {
            var validLocations = new[] { "SecurityCabin", "LostAndFoundOffice" };
            return !string.IsNullOrWhiteSpace(location) && Array.Exists(validLocations, element => element == location);
        }

        /// <summary>
        /// Validates if a date is not in the future
        /// </summary>
        public static bool IsValidPastDate(DateTime date)
        {
            return date <= DateTime.Now;
        }

        /// <summary>
        /// Shows a validation error message
        /// </summary>
        public static void ShowValidationError(string message)
        {
            System.Windows.Forms.MessageBox.Show(message, "Validation Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
        }

        /// <summary>
        /// Shows a success message
        /// </summary>
        public static void ShowSuccessMessage(string message)
        {
            System.Windows.Forms.MessageBox.Show(message, "Success", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
        }
    }
}
