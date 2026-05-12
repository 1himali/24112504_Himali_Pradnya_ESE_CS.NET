# Entity Framework Core Integration - C# Models and DbContext

## Overview
This guide provides the necessary C# models and Entity Framework Core setup for integrating the SQL Server LocalDB database with the Windows Forms application.

---

## 📁 File Structure

```
Data/
├── LostAndFoundContext.cs      ← DbContext
├── Models/
│   ├── User.cs                 ← User model
│   └── Item.cs                 ← Item model
└── Repositories/
	├── UserRepository.cs       ← Data access for Users
	└── ItemRepository.cs       ← Data access for Items
```

---

## 🔧 Step 1: Create DbContext Class

Create file: `Data/LostAndFoundContext.cs`

```csharp
using Microsoft.EntityFrameworkCore;
using _24112504_Himali_Pradnya_ESE_CS.NET.Data.Models;

namespace _24112504_Himali_Pradnya_ESE_CS.NET.Data
{
	/// <summary>
	/// Entity Framework Core DbContext for Campus Lost & Found Management System
	/// </summary>
	public class LostAndFoundContext : DbContext
	{
		// DbSets for tables
		public DbSet<User> Users { get; set; }
		public DbSet<Item> Items { get; set; }

		// Constructor
		public LostAndFoundContext()
		{
		}

		public LostAndFoundContext(DbContextOptions<LostAndFoundContext> options) 
			: base(options)
		{
		}

		/// <summary>
		/// Configure database connection and model relationships
		/// </summary>
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			if (!optionsBuilder.IsConfigured)
			{
				// SQL Server LocalDB connection string
				optionsBuilder.UseSqlServer(
					@"Server=(localdb)\mssqllocaldb;Database=LostAndFoundDB;Integrated Security=true;",
					options => options.CommandTimeout(30)
				);
			}
		}

		/// <summary>
		/// Configure entity relationships and constraints
		/// </summary>
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// Configure Users table
			modelBuilder.Entity<User>(entity =>
			{
				entity.ToTable("Users");
				entity.HasKey(e => e.UserId);

				entity.Property(e => e.Username)
					.IsRequired()
					.HasMaxLength(50);

				entity.Property(e => e.PasswordHash)
					.IsRequired()
					.HasMaxLength(255);

				entity.Property(e => e.RoleType)
					.IsRequired()
					.HasMaxLength(50);

				entity.Property(e => e.Email)
					.HasMaxLength(100);

				entity.Property(e => e.CreatedDate)
					.HasDefaultValueSql("GETDATE()");

				// Add unique constraint on Username
				entity.HasIndex(e => e.Username).IsUnique();
			});

			// Configure Items table
			modelBuilder.Entity<Item>(entity =>
			{
				entity.ToTable("Items");
				entity.HasKey(e => e.ItemId);

				entity.Property(e => e.ItemName)
					.IsRequired()
					.HasMaxLength(100);

				entity.Property(e => e.ItemDescription)
					.HasMaxLength(500);

				entity.Property(e => e.ItemCategory)
					.IsRequired()
					.HasMaxLength(50);

				entity.Property(e => e.ItemColor)
					.HasMaxLength(50);

				entity.Property(e => e.FoundLocation)
					.IsRequired()
					.HasMaxLength(200);

				entity.Property(e => e.CurrentStorageLocation)
					.IsRequired()
					.HasMaxLength(50);

				entity.Property(e => e.FoundBy)
					.HasMaxLength(100);

				entity.Property(e => e.ClaimedByName)
					.HasMaxLength(100);

				entity.Property(e => e.ClaimedByEmail)
					.HasMaxLength(100);

				entity.Property(e => e.ClaimedByPhone)
					.HasMaxLength(20);

				entity.Property(e => e.ItemConditionNotes)
					.HasMaxLength(500);

				entity.Property(e => e.CreatedByRole)
					.IsRequired()
					.HasMaxLength(50);

				entity.Property(e => e.CreatedByUser)
					.HasMaxLength(50);

				entity.Property(e => e.ModifiedByUser)
					.HasMaxLength(50);

				entity.Property(e => e.CreatedDate)
					.HasDefaultValueSql("GETDATE()");

				// Add indexes
				entity.HasIndex(e => e.IsClaimed);
				entity.HasIndex(e => e.CurrentStorageLocation);
				entity.HasIndex(e => e.ItemName);
				entity.HasIndex(e => e.DateFound);
				entity.HasIndex(e => e.ClaimedByEmail);
			});
		}
	}
}
```

---

## 🔧 Step 2: Create User Model

Create file: `Data/Models/User.cs`

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _24112504_Himali_Pradnya_ESE_CS.NET.Data.Models
{
	/// <summary>
	/// Represents a system user with authentication and role information
	/// </summary>
	[Table("Users")]
	public class User
	{
		/// <summary>
		/// Unique identifier for the user
		/// </summary>
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int UserId { get; set; }

		/// <summary>
		/// Username for login (unique)
		/// </summary>
		[Required]
		[StringLength(50)]
		[Index(IsUnique = true)]
		public string Username { get; set; }

		/// <summary>
		/// Hashed password for authentication
		/// </summary>
		[Required]
		[StringLength(255)]
		public string PasswordHash { get; set; }

		/// <summary>
		/// User role: SecurityCabin or LostAndFoundOffice
		/// </summary>
		[Required]
		[StringLength(50)]
		public string RoleType { get; set; }

		/// <summary>
		/// User email address
		/// </summary>
		[StringLength(100)]
		[EmailAddress]
		public string Email { get; set; }

		/// <summary>
		/// Indicates if user account is active
		/// </summary>
		[Required]
		public bool IsActive { get; set; } = true;

		/// <summary>
		/// Date when user account was created
		/// </summary>
		[Required]
		public DateTime CreatedDate { get; set; } = DateTime.Now;

		/// <summary>
		/// Date and time of last login
		/// </summary>
		public DateTime? LastLoginDate { get; set; }

		/// <summary>
		/// Constructor
		/// </summary>
		public User()
		{
			IsActive = true;
			CreatedDate = DateTime.Now;
		}

		/// <summary>
		/// Validate user role
		/// </summary>
		public bool IsValidRole()
		{
			return RoleType == "SecurityCabin" || RoleType == "LostAndFoundOffice";
		}

		/// <summary>
		/// Check if user is from SecurityCabin department
		/// </summary>
		public bool IsSecurityCabinUser()
		{
			return RoleType == "SecurityCabin";
		}

		/// <summary>
		/// Check if user is from LostAndFoundOffice department
		/// </summary>
		public bool IsLostAndFoundOfficeUser()
		{
			return RoleType == "LostAndFoundOffice";
		}
	}
}
```

---

## 🔧 Step 3: Create Item Model

Create file: `Data/Models/Item.cs`

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _24112504_Himali_Pradnya_ESE_CS.NET.Data.Models
{
	/// <summary>
	/// Represents a lost or found item in the system
	/// </summary>
	[Table("Items")]
	public class Item
	{
		/// <summary>
		/// Unique identifier for the item
		/// </summary>
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int ItemId { get; set; }

		/// <summary>
		/// Name of the item
		/// </summary>
		[Required]
		[StringLength(100)]
		public string ItemName { get; set; }

		/// <summary>
		/// Detailed description of the item
		/// </summary>
		[StringLength(500)]
		public string ItemDescription { get; set; }

		/// <summary>
		/// Category of the item (Electronics, Books, Wallet, etc.)
		/// </summary>
		[Required]
		[StringLength(50)]
		public string ItemCategory { get; set; }

		/// <summary>
		/// Color of the item
		/// </summary>
		[StringLength(50)]
		public string ItemColor { get; set; }

		/// <summary>
		/// Date when item was found
		/// </summary>
		[Required]
		public DateTime DateFound { get; set; }

		/// <summary>
		/// Location where item was found
		/// </summary>
		[Required]
		[StringLength(200)]
		public string FoundLocation { get; set; }

		/// <summary>
		/// Current storage location (SecurityCabin or LostAndFoundOffice)
		/// </summary>
		[Required]
		[StringLength(50)]
		public string CurrentStorageLocation { get; set; }

		/// <summary>
		/// Name of person who found the item
		/// </summary>
		[StringLength(100)]
		public string FoundBy { get; set; }

		/// <summary>
		/// Indicates if item has been claimed
		/// </summary>
		[Required]
		public bool IsClaimed { get; set; } = false;

		/// <summary>
		/// Date when item was claimed
		/// </summary>
		public DateTime? DateClaimed { get; set; }

		/// <summary>
		/// Name of person who claimed the item
		/// </summary>
		[StringLength(100)]
		public string ClaimedByName { get; set; }

		/// <summary>
		/// Email of person who claimed the item
		/// </summary>
		[StringLength(100)]
		[EmailAddress]
		public string ClaimedByEmail { get; set; }

		/// <summary>
		/// Phone number of person who claimed the item
		/// </summary>
		[StringLength(20)]
		public string ClaimedByPhone { get; set; }

		/// <summary>
		/// Indicates if claim was verified with proof
		/// </summary>
		[Required]
		public bool ClaimedWithProof { get; set; } = false;

		/// <summary>
		/// Notes about item condition
		/// </summary>
		[StringLength(500)]
		public string ItemConditionNotes { get; set; }

		/// <summary>
		/// Indicates if acknowledgement email was sent
		/// </summary>
		[Required]
		public bool ClaimAcknowledgementSent { get; set; } = false;

		/// <summary>
		/// Role that created this record (SecurityCabin or LostAndFoundOffice)
		/// </summary>
		[Required]
		[StringLength(50)]
		public string CreatedByRole { get; set; }

		/// <summary>
		/// Username of person who created this record
		/// </summary>
		[StringLength(50)]
		public string CreatedByUser { get; set; }

		/// <summary>
		/// Date and time when record was created
		/// </summary>
		[Required]
		public DateTime CreatedDate { get; set; } = DateTime.Now;

		/// <summary>
		/// Date and time when record was last modified
		/// </summary>
		public DateTime? ModifiedDate { get; set; }

		/// <summary>
		/// Username of person who last modified this record
		/// </summary>
		[StringLength(50)]
		public string ModifiedByUser { get; set; }

		/// <summary>
		/// Constructor
		/// </summary>
		public Item()
		{
			IsClaimed = false;
			ClaimedWithProof = false;
			ClaimAcknowledgementSent = false;
			CreatedDate = DateTime.Now;
		}

		/// <summary>
		/// Validate if all required fields are filled
		/// </summary>
		public bool IsValid()
		{
			return !string.IsNullOrEmpty(ItemName) &&
				   !string.IsNullOrEmpty(ItemCategory) &&
				   !string.IsNullOrEmpty(FoundLocation) &&
				   !string.IsNullOrEmpty(CurrentStorageLocation);
		}

		/// <summary>
		/// Check if item is in SecurityCabin
		/// </summary>
		public bool IsInSecurityCabin()
		{
			return CurrentStorageLocation == "SecurityCabin";
		}

		/// <summary>
		/// Check if item is in LostAndFoundOffice
		/// </summary>
		public bool IsInLostAndFoundOffice()
		{
			return CurrentStorageLocation == "LostAndFoundOffice";
		}

		/// <summary>
		/// Get days since item was found
		/// </summary>
		public int GetDaysSinceFound()
		{
			return (int)(DateTime.Now - DateFound).TotalDays;
		}

		/// <summary>
		/// Check if item should be transferred (unclaimed > 7 days)
		/// </summary>
		public bool ShouldBeTransferred()
		{
			return !IsClaimed && IsInSecurityCabin() && GetDaysSinceFound() > 7;
		}
	}
}
```

---

## 🔧 Step 4: Create User Repository

Create file: `Data/Repositories/UserRepository.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using _24112504_Himali_Pradnya_ESE_CS.NET.Data.Models;

namespace _24112504_Himali_Pradnya_ESE_CS.NET.Data.Repositories
{
	/// <summary>
	/// Repository for User data access operations
	/// </summary>
	public class UserRepository
	{
		private readonly LostAndFoundContext _context;

		public UserRepository(LostAndFoundContext context)
		{
			_context = context;
		}

		/// <summary>
		/// Get user by username
		/// </summary>
		public User GetUserByUsername(string username)
		{
			return _context.Users
				.FirstOrDefault(u => u.Username == username && u.IsActive);
		}

		/// <summary>
		/// Authenticate user
		/// </summary>
		public User Authenticate(string username, string passwordHash)
		{
			return _context.Users
				.FirstOrDefault(u => u.Username == username && 
									u.PasswordHash == passwordHash && 
									u.IsActive);
		}

		/// <summary>
		/// Get user by ID
		/// </summary>
		public User GetUserById(int userId)
		{
			return _context.Users.FirstOrDefault(u => u.UserId == userId);
		}

		/// <summary>
		/// Get all active users
		/// </summary>
		public List<User> GetAllActiveUsers()
		{
			return _context.Users.Where(u => u.IsActive).ToList();
		}

		/// <summary>
		/// Get users by role
		/// </summary>
		public List<User> GetUsersByRole(string role)
		{
			return _context.Users
				.Where(u => u.RoleType == role && u.IsActive)
				.ToList();
		}

		/// <summary>
		/// Add new user
		/// </summary>
		public void AddUser(User user)
		{
			_context.Users.Add(user);
			_context.SaveChanges();
		}

		/// <summary>
		/// Update user information
		/// </summary>
		public void UpdateUser(User user)
		{
			_context.Users.Update(user);
			_context.SaveChanges();
		}

		/// <summary>
		/// Update last login date
		/// </summary>
		public void UpdateLastLogin(int userId)
		{
			var user = GetUserById(userId);
			if (user != null)
			{
				user.LastLoginDate = DateTime.Now;
				UpdateUser(user);
			}
		}

		/// <summary>
		/// Deactivate user account
		/// </summary>
		public void DeactivateUser(int userId)
		{
			var user = GetUserById(userId);
			if (user != null)
			{
				user.IsActive = false;
				UpdateUser(user);
			}
		}

		/// <summary>
		/// Check if username exists
		/// </summary>
		public bool UsernameExists(string username)
		{
			return _context.Users.Any(u => u.Username == username);
		}
	}
}
```

---

## 🔧 Step 5: Create Item Repository

Create file: `Data/Repositories/ItemRepository.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using _24112504_Himali_Pradnya_ESE_CS.NET.Data.Models;

namespace _24112504_Himali_Pradnya_ESE_CS.NET.Data.Repositories
{
	/// <summary>
	/// Repository for Item data access operations
	/// </summary>
	public class ItemRepository
	{
		private readonly LostAndFoundContext _context;

		public ItemRepository(LostAndFoundContext context)
		{
			_context = context;
		}

		/// <summary>
		/// Get all items
		/// </summary>
		public List<Item> GetAllItems()
		{
			return _context.Items.OrderByDescending(i => i.CreatedDate).ToList();
		}

		/// <summary>
		/// Get item by ID
		/// </summary>
		public Item GetItemById(int itemId)
		{
			return _context.Items.FirstOrDefault(i => i.ItemId == itemId);
		}

		/// <summary>
		/// Get unclaimed items
		/// </summary>
		public List<Item> GetUnclaimedItems()
		{
			return _context.Items
				.Where(i => i.IsClaimed == false)
				.OrderByDescending(i => i.CreatedDate)
				.ToList();
		}

		/// <summary>
		/// Get claimed items
		/// </summary>
		public List<Item> GetClaimedItems()
		{
			return _context.Items
				.Where(i => i.IsClaimed == true)
				.OrderByDescending(i => i.DateClaimed)
				.ToList();
		}

		/// <summary>
		/// Get items by storage location
		/// </summary>
		public List<Item> GetItemsByLocation(string location)
		{
			return _context.Items
				.Where(i => i.CurrentStorageLocation == location)
				.OrderByDescending(i => i.CreatedDate)
				.ToList();
		}

		/// <summary>
		/// Get SecurityCabin inventory
		/// </summary>
		public List<Item> GetSecurityCabinInventory()
		{
			return GetItemsByLocation("SecurityCabin");
		}

		/// <summary>
		/// Get LostAndFoundOffice inventory
		/// </summary>
		public List<Item> GetLostAndFoundOfficeInventory()
		{
			return GetItemsByLocation("LostAndFoundOffice");
		}

		/// <summary>
		/// Search items by name
		/// </summary>
		public List<Item> SearchByName(string searchTerm)
		{
			return _context.Items
				.Where(i => i.ItemName.Contains(searchTerm) ||
						   i.ItemDescription.Contains(searchTerm) ||
						   i.ClaimedByName.Contains(searchTerm))
				.OrderByDescending(i => i.CreatedDate)
				.ToList();
		}

		/// <summary>
		/// Get unclaimed items older than specified days
		/// </summary>
		public List<Item> GetUnclaimedItemsOlderThanDays(int days)
		{
			var cutoffDate = DateTime.Now.AddDays(-days);
			return _context.Items
				.Where(i => i.IsClaimed == false && i.DateFound < cutoffDate)
				.OrderBy(i => i.DateFound)
				.ToList();
		}

		/// <summary>
		/// Add new item
		/// </summary>
		public void AddItem(Item item)
		{
			item.CreatedDate = DateTime.Now;
			_context.Items.Add(item);
			_context.SaveChanges();
		}

		/// <summary>
		/// Update item
		/// </summary>
		public void UpdateItem(Item item)
		{
			item.ModifiedDate = DateTime.Now;
			_context.Items.Update(item);
			_context.SaveChanges();
		}

		/// <summary>
		/// Delete item
		/// </summary>
		public void DeleteItem(int itemId)
		{
			var item = GetItemById(itemId);
			if (item != null)
			{
				_context.Items.Remove(item);
				_context.SaveChanges();
			}
		}

		/// <summary>
		/// Claim item
		/// </summary>
		public void ClaimItem(int itemId, string claimedByName, string claimedByEmail, 
							 string claimedByPhone, bool withProof)
		{
			var item = GetItemById(itemId);
			if (item != null)
			{
				item.IsClaimed = true;
				item.DateClaimed = DateTime.Now;
				item.ClaimedByName = claimedByName;
				item.ClaimedByEmail = claimedByEmail;
				item.ClaimedByPhone = claimedByPhone;
				item.ClaimedWithProof = withProof;
				UpdateItem(item);
			}
		}

		/// <summary>
		/// Transfer item to LostAndFoundOffice
		/// </summary>
		public void TransferItem(int itemId, string transferredByUser)
		{
			var item = GetItemById(itemId);
			if (item != null && item.CurrentStorageLocation == "SecurityCabin")
			{
				item.CurrentStorageLocation = "LostAndFoundOffice";
				item.ModifiedByUser = transferredByUser;
				UpdateItem(item);
			}
		}

		/// <summary>
		/// Mark acknowledgement as sent
		/// </summary>
		public void MarkAcknowledgementSent(int itemId)
		{
			var item = GetItemById(itemId);
			if (item != null)
			{
				item.ClaimAcknowledgementSent = true;
				UpdateItem(item);
			}
		}

		/// <summary>
		/// Get items by category
		/// </summary>
		public List<Item> GetItemsByCategory(string category)
		{
			return _context.Items
				.Where(i => i.ItemCategory == category)
				.OrderByDescending(i => i.CreatedDate)
				.ToList();
		}

		/// <summary>
		/// Get items by owner email
		/// </summary>
		public List<Item> GetItemsByEmail(string email)
		{
			return _context.Items
				.Where(i => i.ClaimedByEmail == email)
				.OrderByDescending(i => i.DateClaimed)
				.ToList();
		}

		/// <summary>
		/// Get recently added items (last N days)
		/// </summary>
		public List<Item> GetRecentItems(int days)
		{
			var startDate = DateTime.Now.AddDays(-days);
			return _context.Items
				.Where(i => i.CreatedDate >= startDate)
				.OrderByDescending(i => i.CreatedDate)
				.ToList();
		}

		/// <summary>
		/// Get statistics
		/// </summary>
		public Dictionary<string, int> GetStatistics()
		{
			return new Dictionary<string, int>
			{
				{ "TotalItems", _context.Items.Count() },
				{ "ClaimedItems", _context.Items.Count(i => i.IsClaimed) },
				{ "UnclaimedItems", _context.Items.Count(i => !i.IsClaimed) },
				{ "SecurityCabinCount", _context.Items.Count(i => i.CurrentStorageLocation == "SecurityCabin") },
				{ "LostAndFoundOfficeCount", _context.Items.Count(i => i.CurrentStorageLocation == "LostAndFoundOffice") }
			};
		}
	}
}
```

---

## 🔌 Integration with Windows Forms

### Update ItemService to Use Database

```csharp
// In Services/ItemService.cs
using _24112504_Himali_Pradnya_ESE_CS.NET.Data;
using _24112504_Himali_Pradnya_ESE_CS.NET.Data.Models;
using _24112504_Himali_Pradnya_ESE_CS.NET.Data.Repositories;

public class ItemService
{
	private static ItemRepository _itemRepository;
	private static LostAndFoundContext _context;

	static ItemService()
	{
		_context = new LostAndFoundContext();
		_itemRepository = new ItemRepository(_context);
	}

	public static bool AddItem(ItemModel item, string currentUser)
	{
		var dbItem = new Item
		{
			ItemName = item.ItemName,
			ItemDescription = item.Description,
			ItemCategory = item.Category,
			ItemColor = item.ItemColor,
			DateFound = item.DateFound,
			FoundLocation = item.FoundLocation,
			CurrentStorageLocation = item.StorageLocation,
			FoundBy = item.FoundBy,
			IsClaimed = item.IsClaimed,
			ItemConditionNotes = item.ConditionNotes,
			CreatedByRole = SessionManager.GetUserRole(),
			CreatedByUser = currentUser
		};

		try
		{
			_itemRepository.AddItem(dbItem);
			return true;
		}
		catch
		{
			return false;
		}
	}

	// Similar implementations for Update, Delete, Search, etc.
}
```

---

## 📦 Installation Steps

### 1. Install NuGet Packages

In Package Manager Console:

```powershell
Install-Package Microsoft.EntityFrameworkCore
Install-Package Microsoft.EntityFrameworkCore.SqlServer
Install-Package Microsoft.EntityFrameworkCore.Tools
```

### 2. Create Migrations (Optional)

```powershell
Add-Migration InitialCreate
Update-Database
```

### 3. Copy Models and DbContext

Copy all files from this guide into your project's Data folder.

### 4. Update Connection String

In `LostAndFoundContext.cs`, adjust the connection string if needed:

```csharp
optionsBuilder.UseSqlServer(
	@"Server=(localdb)\mssqllocaldb;Database=LostAndFoundDB;Integrated Security=true;"
);
```

---

## ✅ Verification

After setup, verify the database connection:

```csharp
using (var context = new LostAndFoundContext())
{
	var users = context.Users.ToList();
	Console.WriteLine($"Users in database: {users.Count}");

	var items = context.Items.ToList();
	Console.WriteLine($"Items in database: {items.Count}");
}
```

---

**Status:** ✅ READY FOR IMPLEMENTATION  
**Framework:** Entity Framework Core 6.0+  
**Database:** SQL Server LocalDB  
**Target Framework:** .NET 10
