using System;
using System.Collections.Generic;
using System.Text;

namespace _24112504_Himali_Pradnya_ESE_CS.NET.Services
{
    /// <summary>
    /// Handles email operations - validation and notifications
    /// </summary>
    public class EmailService
    {
        /// <summary>
        /// Validates email format
        /// </summary>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Sends acknowledgement email (mock implementation)
        /// </summary>
        public static bool SendAcknowledgementEmail(string toEmail, string itemName, string ownerName)
        {
            if (!IsValidEmail(toEmail))
                return false;

            try
            {
                // Mock implementation - In production, use SMTP
                string subject = "Item Collection Acknowledgement";
                string body = $"Dear {ownerName},\n\nYour item '{itemName}' has been successfully collected from the Campus Lost & Found System.\n\nBest regards,\nCampus Lost & Found Management";

                // In production: Use SmtpClient to send actual email
                // For now, just log the action
                Console.WriteLine($"[EMAIL] To: {toEmail}, Subject: {subject}");

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Sends item found notification (mock implementation)
        /// </summary>
        public static bool SendItemFoundNotification(string toEmail, string itemName)
        {
            if (!IsValidEmail(toEmail))
                return false;

            try
            {
                string subject = "Item Found - Campus Lost & Found";
                string body = $"An item matching your description has been found.\n\nItem: {itemName}\n\nPlease visit the Campus Lost & Found office to claim it.";

                Console.WriteLine($"[EMAIL] To: {toEmail}, Subject: {subject}");

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
