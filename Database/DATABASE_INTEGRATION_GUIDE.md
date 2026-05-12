# Database Integration Guide

## SQL Server LocalDB Database for Campus Lost & Found Management System

### Database Name
**LostAndFoundDB**

### Location
**File Created:** `Database/LostAndFoundDB_Schema.sql`

---

## 🗄️ Database Schema Overview

### Tables Created

#### 1. **Users Table**
Stores user authentication and role information.

| Column | Type | Constraints |
|--------|------|-------------|
| UserId | INT | PRIMARY KEY, IDENTITY |
| Username | VARCHAR(50) | UNIQUE, NOT NULL |
| PasswordHash | VARCHAR(255) | NOT NULL |
| RoleType | VARCHAR(50) | NOT NULL, CHECK (SecurityCabin or LostAndFoundOffice) |
| Email | VARCHAR(100) | Optional |
| IsActive | BIT | NOT NULL, DEFAULT 1 |
| CreatedDate | DATETIME | NOT NULL, DEFAULT GETDATE() |
| LastLoginDate | DATETIME | Optional |

**Indexes:**
- Unique index on Username for fast login lookups

#### 2. **Items Table**
Stores lost and found item records with complete lifecycle tracking.

| Column | Type | Constraints |
|--------|------|-------------|
| ItemId | INT | PRIMARY KEY, IDENTITY |
| ItemName | VARCHAR(100) | NOT NULL |
| ItemDescription | VARCHAR(500) | Optional |
| ItemCategory | VARCHAR(50) | CHECK (predefined categories) |
| ItemColor | VARCHAR(50) | Optional |
| DateFound | DATE | NOT NULL, no future dates |
| FoundLocation | VARCHAR(200) | NOT NULL |
| CurrentStorageLocation | VARCHAR(50) | SecurityCabin or LostAndFoundOffice |
| FoundBy | VARCHAR(100) | Optional |
| IsClaimed | BIT | NOT NULL, DEFAULT 0 |
| DateClaimed | DATE | Optional, must be >= DateFound |
| ClaimedByName | VARCHAR(100) | Optional |
| ClaimedByEmail | VARCHAR(100) | Optional |
| ClaimedByPhone | VARCHAR(20) | Optional |
| ClaimedWithProof | BIT | NOT NULL, DEFAULT 0 |
| ItemConditionNotes | VARCHAR(500) | Optional |
| ClaimAcknowledgementSent | BIT | NOT NULL, DEFAULT 0 |
| CreatedByRole | VARCHAR(50) | SecurityCabin or LostAndFoundOffice |
| CreatedDate | DATETIME | NOT NULL, DEFAULT GETDATE() |
| CreatedByUser | VARCHAR(50) | Optional |
| ModifiedDate | DATETIME | Optional |
| ModifiedByUser | VARCHAR(50) | Optional |

**Indexes:**
- IsClaimed (for filtering claimed vs unclaimed)
- CurrentStorageLocation (for department-specific views)
- ItemName (for search functionality)
- DateFound (for date-based queries)
- ClaimedByEmail (for tracking claims)

---

## 🚀 Getting Started

### Step 1: Execute the SQL Script

1. Open **SQL Server Management Studio** or **SQL Server Management Studio Express**
2. Connect to your local SQL Server instance
3. Open the file: `Database/LostAndFoundDB_Schema.sql`
4. Execute the script (F5 or click Execute)
5. Database will be created with sample data

### Step 2: Verify Database Creation

The script includes verification queries. After execution, check:

```sql
-- Verify tables created
SELECT * FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_SCHEMA = 'dbo' 
  AND TABLE_TYPE = 'BASE TABLE';

-- Verify users
SELECT * FROM [dbo].[Users];

-- Verify sample items
SELECT * FROM [dbo].[Items];
```

### Step 3: Connection String

Use this connection string in your C# application:

```csharp
// SQL Server LocalDB
string connectionString = @"Server=(localdb)\mssqllocaldb;Database=LostAndFoundDB;Integrated Security=true;";

// Or with Visual Studio
string connectionString = @"Server=(LocalDB)\MSSQLLocalDB;Database=LostAndFoundDB;Integrated Security=true;";
```

---

## 📊 Default Data

### Users
| Username | Password | Role |
|----------|----------|------|
| security | 1234 | SecurityCabin |
| lostfound | 1234 | LostAndFoundOffice |

### Sample Items (7 Items)
- 3 Unclaimed items in SecurityCabin
- 2 Claimed items in LostAndFoundOffice
- 2 Unclaimed items in LostAndFoundOffice

---

## 🔍 Key Queries Included

The SQL script includes 20 pre-built queries:

### SELECT Queries
1. **All Items** - Complete inventory
2. **Claimed Items** - Items that have been claimed
3. **Unclaimed Items** - Items waiting for owner
4. **SecurityCabin Inventory** - Items in security area
5. **LostAndFoundOffice Inventory** - Items in main office
6. **Unclaimed Items > 7 Days** - Items ready for transfer
7. **Search by Name** - Text search functionality
8. **Search by Email** - Find claims by email

### UPDATE Queries
9. **Claim Item** - Mark as claimed with owner details
10. **Send Acknowledgement** - Update email sent status
11. **Transfer Item** - Move to LostAndFoundOffice
12. **Update Item Details** - Modify item information

### DELETE Queries
13. **Delete Item** - Remove single item
14. **Delete Old Claimed Items** - Archive after 90 days

### STATISTICS Queries
15. **Item Summary** - Count statistics
16. **Items by Category** - Group and count
17. **Recent Activity** - Last 7 days
18. **Awaiting Acknowledgement** - Pending emails
19. **User Authentication** - Login verification
20. **Update Last Login** - Audit trail

---

## 💾 Integrating with C# Application

### Option 1: Using Entity Framework Core (Recommended)

```csharp
using Microsoft.EntityFrameworkCore;

public class LostAndFoundContext : DbContext
{
	public DbSet<User> Users { get; set; }
	public DbSet<Item> Items { get; set; }

	protected override void OnConfiguring(DbContextOptionsBuilder options)
	{
		options.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=LostAndFoundDB;Integrated Security=true;");
	}
}
```

### Option 2: Using ADO.NET (Traditional)

```csharp
using System.Data.SqlClient;

public class DatabaseConnection
{
	private string connectionString = @"Server=(localdb)\mssqllocaldb;Database=LostAndFoundDB;Integrated Security=true;";

	public SqlConnection GetConnection()
	{
		return new SqlConnection(connectionString);
	}
}
```

---

## 🔐 Security Features

### Implemented in Database
- ✅ Role-based access (CHECK constraints)
- ✅ Data validation (CHECK constraints)
- ✅ Audit trail (CreatedDate, ModifiedDate)
- ✅ User tracking (CreatedBy, ModifiedBy)
- ✅ Claim proof verification
- ✅ Email validation fields

### Additional Recommendations
- Hash passwords in application (bcrypt, PBKDF2)
- Implement row-level security (RLS) for department separation
- Enable SQL Server Audit feature
- Use parameterized queries to prevent SQL injection
- Implement database backups

---

## 📝 Common Operations

### Add New Item
```sql
INSERT INTO [dbo].[Items] 
(ItemName, ItemDescription, ItemCategory, ItemColor, DateFound, 
 FoundLocation, CurrentStorageLocation, FoundBy, CreatedByRole, CreatedByUser)
VALUES 
('Item Name', 'Description', 'Electronics', 'Blue', CAST(GETDATE() AS DATE),
 'Location', 'SecurityCabin', 'Finder Name', 'SecurityCabin', 'security');
```

### Claim Item
```sql
UPDATE [dbo].[Items]
SET IsClaimed = 1,
	DateClaimed = CAST(GETDATE() AS DATE),
	ClaimedByName = 'Claimer Name',
	ClaimedByEmail = 'email@example.com',
	ClaimedByPhone = '555-0123',
	ClaimedWithProof = 1
WHERE ItemId = 1;
```

### Search Items
```sql
SELECT * FROM [dbo].[Items]
WHERE ItemName LIKE '%search%'
   OR ItemDescription LIKE '%search%'
ORDER BY DateFound DESC;
```

### Transfer to LostAndFoundOffice
```sql
UPDATE [dbo].[Items]
SET CurrentStorageLocation = 'LostAndFoundOffice'
WHERE ItemId = 1 AND IsClaimed = 0;
```

---

## 📋 Database Maintenance

### Backup Database
```sql
BACKUP DATABASE [LostAndFoundDB] 
TO DISK = 'C:\Backups\LostAndFoundDB.bak';
```

### View Database Size
```sql
SELECT 
	CONVERT(DECIMAL(10,2), SUM(size) * 8 / 1024.0) AS SizeMB
FROM sys.master_files
WHERE database_id = DB_ID('LostAndFoundDB');
```

### Delete Old Data (After 1 Year)
```sql
DELETE FROM [dbo].[Items]
WHERE IsClaimed = 1 
  AND DateClaimed <= DATEADD(YEAR, -1, CAST(GETDATE() AS DATE));
```

---

## 🎯 Database Development Workflow

### 1. Setup Phase
- Execute LostAndFoundDB_Schema.sql
- Verify tables and data
- Test connection from application

### 2. Development Phase
- Use sample data for testing
- Add more test data as needed
- Test all CRUD operations

### 3. Testing Phase
- Run performance tests
- Verify indexes working
- Test with larger datasets

### 4. Production Phase
- Update password hashes
- Configure backups
- Enable monitoring
- Document changes

---

## 🔧 Troubleshooting

### Issue: "Cannot connect to (localdb)\mssqllocaldb"
**Solution:** 
- Verify SQL Server LocalDB is installed
- Check instance name: `sqllocaldb i` in command prompt
- Create instance if needed: `sqllocaldb c`

### Issue: "Database already exists"
**Solution:**
The script includes a DROP statement. If it fails:
```sql
ALTER DATABASE LostAndFoundDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
DROP DATABASE LostAndFoundDB;
```

### Issue: "Cannot access Users table"
**Solution:**
- Verify tables exist: `SELECT * FROM INFORMATION_SCHEMA.TABLES`
- Check database context: `SELECT DB_NAME()`
- Ensure you're connected to LostAndFoundDB

---

## 📚 Next Steps

1. **Run the SQL Script** - Execute LostAndFoundDB_Schema.sql
2. **Verify Creation** - Run verification queries
3. **Test Queries** - Execute sample SELECT/UPDATE/DELETE queries
4. **Connect Application** - Update connection string in C# code
5. **Implement CRUD** - Use ItemService with database

---

## 📞 Support Resources

- **SQL Server LocalDB:** https://docs.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb
- **SQL Server Management Studio:** https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms
- **Entity Framework Core:** https://docs.microsoft.com/en-us/ef/core/
- **ADO.NET:** https://docs.microsoft.com/en-us/dotnet/framework/data/adonet/

---

**Database Status:** ✅ READY FOR USE  
**Compatibility:** SQL Server 2016+ / LocalDB  
**Last Updated:** 2024
