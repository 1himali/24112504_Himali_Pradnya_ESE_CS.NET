using System;
using System.Collections.Generic;
using System.Text;

namespace _24112504_Himali_Pradnya_ESE_CS.NET.Models
{
    /// <summary>
    /// Represents a lost or found item in the system
    /// </summary>
    public class ItemModel
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string Description { get; set; }
        public string Category { get; set; } // Electronics, Books, Wallet, ID Card, Bag, Accessories, Keys, Others
        public string ItemColor { get; set; }
        public string FoundLocation { get; set; }
        public DateTime DateFound { get; set; }
        public string StorageLocation { get; set; } // SecurityCabin or LostAndFoundOffice
        public string FoundBy { get; set; }
        public bool IsClaimed { get; set; }

        // Owner Details
        public string OwnerName { get; set; }
        public string OwnerEmail { get; set; }
        public string OwnerPhone { get; set; }
        public DateTime? CollectionDate { get; set; }
        public bool ProofVerified { get; set; }
        public string ConditionNotes { get; set; }

        // System fields
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }

        public ItemModel()
        {
            IsClaimed = false;
            ProofVerified = false;
            CreatedDate = DateTime.Now;
        }
    }
}
