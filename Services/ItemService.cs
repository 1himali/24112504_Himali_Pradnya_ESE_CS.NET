using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using _24112504_Himali_Pradnya_ESE_CS.NET.Models;

namespace _24112504_Himali_Pradnya_ESE_CS.NET.Services
{
    /// <summary>
    /// Handles item management operations - CRUD operations
    /// </summary>
    public class ItemService
    {
        // Mock database - In production, use actual database
        private static List<ItemModel> items = new List<ItemModel>();
        private static int nextItemId = 1;

        /// <summary>
        /// Adds a new item to the system
        /// </summary>
        public static bool AddItem(ItemModel item, string currentUser)
        {
            if (item == null)
                return false;

            item.ItemId = nextItemId++;
            item.CreatedBy = currentUser;
            item.CreatedDate = DateTime.Now;
            items.Add(item);
            return true;
        }

        /// <summary>
        /// Updates an existing item
        /// </summary>
        public static bool UpdateItem(ItemModel item, string currentUser)
        {
            if (item == null || item.ItemId == 0)
                return false;

            var existingItem = items.FirstOrDefault(i => i.ItemId == item.ItemId);
            if (existingItem == null)
                return false;

            item.ModifiedBy = currentUser;
            item.ModifiedDate = DateTime.Now;

            // Update all properties
            existingItem.ItemName = item.ItemName;
            existingItem.Description = item.Description;
            existingItem.Category = item.Category;
            existingItem.ItemColor = item.ItemColor;
            existingItem.FoundLocation = item.FoundLocation;
            existingItem.DateFound = item.DateFound;
            existingItem.StorageLocation = item.StorageLocation;
            existingItem.FoundBy = item.FoundBy;
            existingItem.IsClaimed = item.IsClaimed;
            existingItem.OwnerName = item.OwnerName;
            existingItem.OwnerEmail = item.OwnerEmail;
            existingItem.OwnerPhone = item.OwnerPhone;
            existingItem.CollectionDate = item.CollectionDate;
            existingItem.ProofVerified = item.ProofVerified;
            existingItem.ConditionNotes = item.ConditionNotes;
            existingItem.ModifiedBy = currentUser;
            existingItem.ModifiedDate = DateTime.Now;

            return true;
        }

        /// <summary>
        /// Deletes an item from the system
        /// </summary>
        public static bool DeleteItem(int itemId)
        {
            var item = items.FirstOrDefault(i => i.ItemId == itemId);
            if (item == null)
                return false;

            items.Remove(item);
            return true;
        }

        /// <summary>
        /// Gets an item by ID
        /// </summary>
        public static ItemModel GetItemById(int itemId)
        {
            return items.FirstOrDefault(i => i.ItemId == itemId);
        }

        /// <summary>
        /// Gets all items for a specific storage location
        /// </summary>
        public static List<ItemModel> GetItemsByLocation(string location)
        {
            return items.Where(i => i.StorageLocation == location).ToList();
        }

        /// <summary>
        /// Searches items by name or description
        /// </summary>
        public static List<ItemModel> SearchItems(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return items;

            return items.Where(i => 
                i.ItemName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                i.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                i.OwnerName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        /// <summary>
        /// Gets all items
        /// </summary>
        public static List<ItemModel> GetAllItems()
        {
            return items;
        }

        /// <summary>
        /// Marks an item as claimed
        /// </summary>
        public static bool ClaimItem(int itemId, string claimedBy, DateTime claimDate)
        {
            var item = GetItemById(itemId);
            if (item == null)
                return false;

            item.IsClaimed = true;
            item.CollectionDate = claimDate;
            item.ModifiedBy = claimedBy;
            item.ModifiedDate = DateTime.Now;
            return true;
        }

        /// <summary>
        /// Gets unclaimed items older than specified days
        /// </summary>
        public static List<ItemModel> GetUnclaimedItemsOlderThanDays(int days)
        {
            var cutoffDate = DateTime.Now.AddDays(-days);
            return items.Where(i => !i.IsClaimed && i.DateFound < cutoffDate).ToList();
        }
    }
}
