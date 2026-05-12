-- ====================================================
-- Campus Lost & Found Management System
-- SQL Server LocalDB Database Schema
-- Database Name: LostAndFoundDB
-- ====================================================
-- Project: 24112504_Himali_Pradnya_ESE_CS.NET
-- Created: 2024
-- Purpose: Complete database schema for Lost & Found management
-- ====================================================

-- ====================================================
-- STEP 1: CREATE DATABASE
-- ====================================================
-- Drop database if it exists (for clean setup)
IF EXISTS (SELECT * FROM sys.databases WHERE name = 'LostAndFoundDB')
BEGIN
	ALTER DATABASE LostAndFoundDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
	DROP DATABASE LostAndFoundDB;
END
GO

-- Create the database
CREATE DATABASE LostAndFoundDB;
GO

-- ====================================================
-- STEP 2: USE DATABASE
-- ====================================================
USE LostAndFoundDB;
GO

-- ====================================================
-- STEP 3: CREATE TABLES
-- ====================================================

-- ====================================================
-- TABLE: Users
-- Purpose: Store user authentication and role information
-- ====================================================
CREATE TABLE [dbo].[Users]
(
	[UserId] INT PRIMARY KEY IDENTITY(1, 1),
	[Username] VARCHAR(50) NOT NULL UNIQUE,
	[PasswordHash] VARCHAR(255) NOT NULL,
	[RoleType] VARCHAR(50) NOT NULL,
	[Email] VARCHAR(100),
	[IsActive] BIT NOT NULL DEFAULT 1,
	[CreatedDate] DATETIME NOT NULL DEFAULT GETDATE(),
	[LastLoginDate] DATETIME,

	-- Constraints
	CONSTRAINT [CK_RoleType] CHECK ([RoleType] IN ('SecurityCabin', 'LostAndFoundOffice'))
);

-- Create index on Username for faster login lookups
CREATE UNIQUE INDEX [IX_Users_Username] ON [dbo].[Users]([Username]);
GO

-- ====================================================
-- TABLE: Items
-- Purpose: Store lost and found item records
-- ====================================================
CREATE TABLE [dbo].[Items]
(
	[ItemId] INT PRIMARY KEY IDENTITY(1, 1),
	[ItemName] VARCHAR(100) NOT NULL,
	[ItemDescription] VARCHAR(500),
	[ItemCategory] VARCHAR(50) NOT NULL,
	[ItemColor] VARCHAR(50),
	[DateFound] DATE NOT NULL,
	[FoundLocation] VARCHAR(200) NOT NULL,
	[CurrentStorageLocation] VARCHAR(50) NOT NULL,
	[FoundBy] VARCHAR(100),

	-- Claim Information
	[IsClaimed] BIT NOT NULL DEFAULT 0,
	[DateClaimed] DATE,
	[ClaimedByName] VARCHAR(100),
	[ClaimedByEmail] VARCHAR(100),
	[ClaimedByPhone] VARCHAR(20),
	[ClaimedWithProof] BIT NOT NULL DEFAULT 0,

	-- Additional Information
	[ItemConditionNotes] VARCHAR(500),
	[ClaimAcknowledgementSent] BIT NOT NULL DEFAULT 0,
	[CreatedByRole] VARCHAR(50) NOT NULL,

	-- Audit Information
	[CreatedDate] DATETIME NOT NULL DEFAULT GETDATE(),
	[CreatedByUser] VARCHAR(50),
	[ModifiedDate] DATETIME,
	[ModifiedByUser] VARCHAR(50),

	-- Constraints
	CONSTRAINT [CK_ItemCategory] CHECK ([ItemCategory] IN ('Electronics', 'Books', 'Wallet', 'ID Card', 'Bag', 'Accessories', 'Keys', 'Others')),
	CONSTRAINT [CK_StorageLocation] CHECK ([CurrentStorageLocation] IN ('SecurityCabin', 'LostAndFoundOffice')),
	CONSTRAINT [CK_CreatedByRole] CHECK ([CreatedByRole] IN ('SecurityCabin', 'LostAndFoundOffice')),
	CONSTRAINT [CK_DateFound_NotFuture] CHECK ([DateFound] <= CAST(GETDATE() AS DATE)),
	CONSTRAINT [CK_DateClaimed_AfterFound] CHECK ([DateClaimed] IS NULL OR [DateClaimed] >= [DateFound])
);

-- Create indexes for common queries
CREATE INDEX [IX_Items_IsClaimed] ON [dbo].[Items]([IsClaimed]);
CREATE INDEX [IX_Items_StorageLocation] ON [dbo].[Items]([CurrentStorageLocation]);
CREATE INDEX [IX_Items_ItemName] ON [dbo].[Items]([ItemName]);
CREATE INDEX [IX_Items_DateFound] ON [dbo].[Items]([DateFound]);
CREATE INDEX [IX_Items_ClaimedByEmail] ON [dbo].[Items]([ClaimedByEmail]);
GO

-- ====================================================
-- STEP 4: INSERT DEFAULT USERS
-- ====================================================
INSERT INTO [dbo].[Users] ([Username], [PasswordHash], [RoleType], [Email], [IsActive])
VALUES 
	('security', '1234', 'SecurityCabin', 'security@campus.edu', 1),
	('lostfound', '1234', 'LostAndFoundOffice', 'lostfound@campus.edu', 1);
GO

-- ====================================================
-- STEP 5: INSERT SAMPLE ITEMS (OPTIONAL DATA)
-- ====================================================
-- These sample items demonstrate various scenarios
INSERT INTO [dbo].[Items] 
(
	[ItemName], [ItemDescription], [ItemCategory], [ItemColor], 
	[DateFound], [FoundLocation], [CurrentStorageLocation], [FoundBy],
	[IsClaimed], [DateClaimed], [ClaimedByName], [ClaimedByEmail], [ClaimedByPhone],
	[ClaimedWithProof], [ItemConditionNotes], [ClaimAcknowledgementSent], [CreatedByRole], [CreatedByUser]
)
VALUES 
-- Unclaimed items in SecurityCabin
('Lost Keys', 'Blue keychain with silver ring', 'Keys', 'Blue', 
 CAST(GETDATE() AS DATE), 'Library Entrance', 'SecurityCabin', 'John Smith',
 0, NULL, NULL, NULL, NULL,
 0, 'Minor scratches on ring', 0, 'SecurityCabin', 'security'),

('Black Wallet', 'Leather wallet with credit cards', 'Wallet', 'Black',
 CAST(DATEADD(DAY, -2, GETDATE()) AS DATE), 'Student Cafeteria', 'SecurityCabin', 'Jane Doe',
 0, NULL, NULL, NULL, NULL,
 0, 'Good condition', 0, 'SecurityCabin', 'security'),

('Mathematics Textbook', 'Calculus textbook, Edition 12', 'Books', 'Red',
 CAST(DATEADD(DAY, -5, GETDATE()) AS DATE), 'Classroom 101', 'SecurityCabin', 'Tom Wilson',
 0, NULL, NULL, NULL, NULL,
 0, 'Some page markings', 0, 'SecurityCabin', 'security'),

-- Claimed items in LostAndFoundOffice
('Silver Watch', 'Swiss made analog watch', 'Accessories', 'Silver',
 CAST(DATEADD(DAY, -10, GETDATE()) AS DATE), 'Gym', 'LostAndFoundOffice', 'Mike Johnson',
 1, CAST(DATEADD(DAY, -1, GETDATE()) AS DATE), 'Sarah Miller', 'sarah.miller@email.com', '555-0101',
 1, 'Working condition', 1, 'SecurityCabin', 'security'),

('iPhone 14', 'Space gray smartphone with case', 'Electronics', 'Gray',
 CAST(DATEADD(DAY, -8, GETDATE()) AS DATE), 'Library Study Area', 'LostAndFoundOffice', 'Alex Brown',
 1, CAST(DATEADD(DAY, -3, GETDATE()) AS DATE), 'Chris Anderson', 'chris.anderson@email.com', '555-0102',
 1, 'Screen intact, battery at 60%', 1, 'SecurityCabin', 'security'),

-- Items transferred to LostAndFoundOffice (old unclaimed)
('Red Backpack', 'School backpack with multiple pockets', 'Bag', 'Red',
 CAST(DATEADD(DAY, -15, GETDATE()) AS DATE), 'Parking Lot', 'LostAndFoundOffice', 'Lisa Chen',
 0, NULL, NULL, NULL, NULL,
 0, 'One zipper broken', 0, 'SecurityCabin', 'security'),

('ID Card - John Doe', 'University ID Card', 'ID Card', 'Multicolor',
 CAST(DATEADD(DAY, -12, GETDATE()) AS DATE), 'Campus Entrance', 'LostAndFoundOffice', 'Security Guard',
 0, NULL, NULL, NULL, NULL,
 0, 'No damage', 0, 'SecurityCabin', 'security');
GO

-- ====================================================
-- STEP 6: SAMPLE SELECT QUERIES
-- ====================================================

-- ====================================================
-- QUERY 1: Select ALL Items
-- ====================================================
-- Description: Retrieve all items in the system
-- Usage: For viewing complete inventory
PRINT '-- QUERY 1: SELECT ALL ITEMS --';
SELECT 
	[ItemId],
	[ItemName],
	[ItemDescription],
	[ItemCategory],
	[ItemColor],
	[DateFound],
	[FoundLocation],
	[CurrentStorageLocation],
	[FoundBy],
	[IsClaimed],
	[DateClaimed],
	[ClaimedByName],
	[ClaimedByEmail],
	[CreatedDate]
FROM [dbo].[Items]
ORDER BY [CreatedDate] DESC;
GO

-- ====================================================
-- QUERY 2: Select ALL CLAIMED Items
-- ====================================================
-- Description: Retrieve items that have been claimed
-- Usage: For reporting claimed items
PRINT '-- QUERY 2: SELECT CLAIMED ITEMS --';
SELECT 
	[ItemId],
	[ItemName],
	[DateFound],
	[DateClaimed],
	[ClaimedByName],
	[ClaimedByEmail],
	[ClaimedWithProof],
	[ClaimAcknowledgementSent]
FROM [dbo].[Items]
WHERE [IsClaimed] = 1
ORDER BY [DateClaimed] DESC;
GO

-- ====================================================
-- QUERY 3: Select ALL UNCLAIMED Items
-- ====================================================
-- Description: Retrieve items that have NOT been claimed
-- Usage: For processing claims
PRINT '-- QUERY 3: SELECT UNCLAIMED ITEMS --';
SELECT 
	[ItemId],
	[ItemName],
	[ItemDescription],
	[ItemCategory],
	[DateFound],
	[FoundLocation],
	[CurrentStorageLocation],
	[FoundBy],
	[ItemConditionNotes]
FROM [dbo].[Items]
WHERE [IsClaimed] = 0
ORDER BY [DateFound] DESC;
GO

-- ====================================================
-- QUERY 4: Select SecurityCabin Inventory
-- ====================================================
-- Description: Retrieve all items currently in SecurityCabin
-- Usage: For SecurityCabin role view
PRINT '-- QUERY 4: SELECT SECURITYCABIN INVENTORY --';
SELECT 
	[ItemId],
	[ItemName],
	[ItemCategory],
	[ItemColor],
	[DateFound],
	[FoundBy],
	[IsClaimed],
	[ItemConditionNotes]
FROM [dbo].[Items]
WHERE [CurrentStorageLocation] = 'SecurityCabin'
ORDER BY [DateFound] DESC;
GO

-- ====================================================
-- QUERY 5: Select LostAndFoundOffice Inventory
-- ====================================================
-- Description: Retrieve all items in LostAndFoundOffice
-- Usage: For LostAndFoundOffice role view
PRINT '-- QUERY 5: SELECT LOSTANDFOUNDOFFICE INVENTORY --';
SELECT 
	[ItemId],
	[ItemName],
	[ItemCategory],
	[DateFound],
	[IsClaimed],
	[DateClaimed],
	[ClaimedByName]
FROM [dbo].[Items]
WHERE [CurrentStorageLocation] = 'LostAndFoundOffice'
ORDER BY [DateFound] DESC;
GO

-- ====================================================
-- QUERY 6: Select UNCLAIMED Items Older Than 7 Days
-- ====================================================
-- Description: Identify items for transfer (unclaimed for > 7 days)
-- Usage: For determining which items to transfer from SecurityCabin to LostAndFoundOffice
PRINT '-- QUERY 6: SELECT UNCLAIMED ITEMS OLDER THAN 7 DAYS --';
SELECT 
	[ItemId],
	[ItemName],
	[ItemCategory],
	[ItemColor],
	[DateFound],
	DATEDIFF(DAY, [DateFound], CAST(GETDATE() AS DATE)) AS [DaysInStorage],
	[FoundLocation],
	[CurrentStorageLocation]
FROM [dbo].[Items]
WHERE [IsClaimed] = 0 
  AND [DateFound] <= DATEADD(DAY, -7, CAST(GETDATE() AS DATE))
ORDER BY [DateFound] ASC;
GO

-- ====================================================
-- QUERY 7: Search Items by Name
-- ====================================================
-- Description: Search for specific items by name (with wildcard)
-- Usage: For user search functionality
-- Parameter: @SearchTerm (example: 'Key')
PRINT '-- QUERY 7: SEARCH ITEMS BY NAME --';
DECLARE @SearchTerm VARCHAR(100) = 'Key';
SELECT 
	[ItemId],
	[ItemName],
	[ItemDescription],
	[ItemCategory],
	[DateFound],
	[CurrentStorageLocation],
	[IsClaimed],
	[FoundBy]
FROM [dbo].[Items]
WHERE [ItemName] LIKE '%' + @SearchTerm + '%'
   OR [ItemDescription] LIKE '%' + @SearchTerm + '%'
ORDER BY [DateFound] DESC;
GO

-- ====================================================
-- QUERY 8: Search Items by Email (for Claimed Items)
-- ====================================================
-- Description: Find items claimed by specific email
-- Usage: For tracking individual claims
-- Parameter: @Email (example: 'sarah.miller@email.com')
PRINT '-- QUERY 8: SEARCH CLAIMED ITEMS BY EMAIL --';
DECLARE @Email VARCHAR(100) = 'sarah.miller@email.com';
SELECT 
	[ItemId],
	[ItemName],
	[DateFound],
	[DateClaimed],
	[ClaimedByName],
	[ClaimedByPhone],
	[ClaimAcknowledgementSent]
FROM [dbo].[Items]
WHERE [ClaimedByEmail] = @Email
ORDER BY [DateClaimed] DESC;
GO

-- ====================================================
-- STEP 7: SAMPLE UPDATE QUERIES
-- ====================================================

-- ====================================================
-- QUERY 9: Claim an Item
-- ====================================================
-- Description: Mark an item as claimed with owner details
-- Usage: When processing item claim
-- Parameters: ItemId, ClaimedByName, ClaimedByEmail, ClaimedByPhone, WithProof
PRINT '-- QUERY 9: UPDATE - CLAIM AN ITEM --';
-- Example: Claiming ItemId 1
UPDATE [dbo].[Items]
SET 
	[IsClaimed] = 1,
	[DateClaimed] = CAST(GETDATE() AS DATE),
	[ClaimedByName] = 'John Smith',
	[ClaimedByEmail] = 'john.smith@email.com',
	[ClaimedByPhone] = '555-0123',
	[ClaimedWithProof] = 1,
	[ModifiedDate] = GETDATE(),
	[ModifiedByUser] = 'lostfound'
WHERE [ItemId] = 1;
GO

-- ====================================================
-- QUERY 10: Send Claim Acknowledgement
-- ====================================================
-- Description: Update acknowledgement status after sending email
-- Usage: After email is successfully sent
-- Parameter: ItemId
PRINT '-- QUERY 10: UPDATE - SEND CLAIM ACKNOWLEDGEMENT --';
-- Example: Updating ItemId 1
UPDATE [dbo].[Items]
SET 
	[ClaimAcknowledgementSent] = 1,
	[ModifiedDate] = GETDATE(),
	[ModifiedByUser] = 'lostfound'
WHERE [ItemId] = 1
  AND [IsClaimed] = 1;
GO

-- ====================================================
-- QUERY 11: Transfer Item to LostAndFoundOffice
-- ====================================================
-- Description: Move unclaimed item from SecurityCabin to LostAndFoundOffice
-- Usage: During automated transfer process (items unclaimed > 7 days)
-- Parameter: ItemId
PRINT '-- QUERY 11: UPDATE - TRANSFER ITEM TO LOSTANDFOUNDOFFICE --';
-- Example: Transferring ItemId 3
UPDATE [dbo].[Items]
SET 
	[CurrentStorageLocation] = 'LostAndFoundOffice',
	[ModifiedDate] = GETDATE(),
	[ModifiedByUser] = 'security'
WHERE [ItemId] = 3
  AND [CurrentStorageLocation] = 'SecurityCabin'
  AND [IsClaimed] = 0;
GO

-- ====================================================
-- QUERY 12: Update Item Information
-- ====================================================
-- Description: Update item details (name, description, condition)
-- Usage: When correcting or adding information
-- Parameter: ItemId
PRINT '-- QUERY 12: UPDATE - MODIFY ITEM DETAILS --';
-- Example: Updating ItemId 1
UPDATE [dbo].[Items]
SET 
	[ItemName] = 'Updated Item Name',
	[ItemDescription] = 'Updated description',
	[ItemConditionNotes] = 'Updated condition notes',
	[ModifiedDate] = GETDATE(),
	[ModifiedByUser] = 'security'
WHERE [ItemId] = 1;
GO

-- ====================================================
-- STEP 8: SAMPLE DELETE QUERIES
-- ====================================================

-- ====================================================
-- QUERY 13: Delete an Item
-- ====================================================
-- Description: Remove an item from the system
-- Usage: When removing erroneous or obsolete entries
-- Parameter: ItemId
PRINT '-- QUERY 13: DELETE - REMOVE AN ITEM --';
-- Example: Deleting ItemId 99 (non-existent in sample data)
-- Uncomment to execute:
-- DELETE FROM [dbo].[Items]
-- WHERE [ItemId] = 99;
-- GO

-- ====================================================
-- QUERY 14: Delete All Claimed Items Older Than 90 Days
-- ====================================================
-- Description: Archive/delete old claimed items
-- Usage: Data cleanup and archival
PRINT '-- QUERY 14: DELETE - REMOVE OLD CLAIMED ITEMS --';
-- Example: Delete items claimed more than 90 days ago
-- Uncomment to execute:
-- DELETE FROM [dbo].[Items]
-- WHERE [IsClaimed] = 1 
--   AND [DateClaimed] <= DATEADD(DAY, -90, CAST(GETDATE() AS DATE));
-- GO

-- ====================================================
-- STEP 9: ADDITIONAL USEFUL QUERIES
-- ====================================================

-- ====================================================
-- QUERY 15: Get Statistics - Item Summary
-- ====================================================
-- Description: Generate summary statistics about items
-- Usage: For reporting and analytics
PRINT '-- QUERY 15: STATISTICS - ITEM SUMMARY --';
SELECT 
	COUNT(*) AS [TotalItems],
	SUM(CASE WHEN [IsClaimed] = 1 THEN 1 ELSE 0 END) AS [ClaimedItems],
	SUM(CASE WHEN [IsClaimed] = 0 THEN 1 ELSE 0 END) AS [UnclaimedItems],
	SUM(CASE WHEN [CurrentStorageLocation] = 'SecurityCabin' THEN 1 ELSE 0 END) AS [SecurityCabinCount],
	SUM(CASE WHEN [CurrentStorageLocation] = 'LostAndFoundOffice' THEN 1 ELSE 0 END) AS [LostAndFoundOfficeCount],
	COUNT(DISTINCT [ItemCategory]) AS [UniqueCategories]
FROM [dbo].[Items];
GO

-- ====================================================
-- QUERY 16: Get Items by Category
-- ====================================================
-- Description: List all items grouped by category
-- Usage: For category-based browsing
PRINT '-- QUERY 16: STATISTICS - ITEMS BY CATEGORY --';
SELECT 
	[ItemCategory],
	COUNT(*) AS [Count],
	SUM(CASE WHEN [IsClaimed] = 1 THEN 1 ELSE 0 END) AS [Claimed],
	SUM(CASE WHEN [IsClaimed] = 0 THEN 1 ELSE 0 END) AS [Unclaimed]
FROM [dbo].[Items]
GROUP BY [ItemCategory]
ORDER BY [Count] DESC;
GO

-- ====================================================
-- QUERY 17: Recent Activity (Last 7 Days)
-- ====================================================
-- Description: Items added or claimed in the last 7 days
-- Usage: For activity tracking and reports
PRINT '-- QUERY 17: STATISTICS - RECENT ACTIVITY --';
SELECT 
	[ItemId],
	[ItemName],
	[DateFound],
	[DateClaimed],
	[IsClaimed],
	CASE 
		WHEN [DateClaimed] IS NOT NULL THEN 'Claimed'
		WHEN [CreatedDate] >= DATEADD(DAY, -7, GETDATE()) THEN 'Recently Added'
		ELSE 'Other'
	END AS [Status]
FROM [dbo].[Items]
WHERE [CreatedDate] >= DATEADD(DAY, -7, GETDATE())
   OR ([DateClaimed] >= DATEADD(DAY, -7, GETDATE()) AND [DateClaimed] IS NOT NULL)
ORDER BY [DateClaimed] DESC, [CreatedDate] DESC;
GO

-- ====================================================
-- QUERY 18: Items Awaiting Acknowledgement
-- ====================================================
-- Description: Claimed items that haven't received acknowledgement email
-- Usage: For sending pending emails
PRINT '-- QUERY 18: CLAIMED ITEMS AWAITING ACKNOWLEDGEMENT --';
SELECT 
	[ItemId],
	[ItemName],
	[DateClaimed],
	[ClaimedByName],
	[ClaimedByEmail],
	[ClaimedByPhone]
FROM [dbo].[Items]
WHERE [IsClaimed] = 1
  AND [ClaimAcknowledgementSent] = 0
ORDER BY [DateClaimed] ASC;
GO

-- ====================================================
-- QUERY 19: Verify User Authentication
-- ====================================================
-- Description: Authenticate user by username and password
-- Usage: For login functionality
-- Parameters: @Username, @PasswordHash
PRINT '-- QUERY 19: AUTHENTICATE USER --';
DECLARE @Username VARCHAR(50) = 'security';
DECLARE @PasswordHash VARCHAR(255) = '1234';

SELECT 
	[UserId],
	[Username],
	[RoleType],
	[Email],
	[IsActive],
	[LastLoginDate]
FROM [dbo].[Users]
WHERE [Username] = @Username
  AND [PasswordHash] = @PasswordHash
  AND [IsActive] = 1;
GO

-- ====================================================
-- QUERY 20: Update Last Login Date
-- ====================================================
-- Description: Record user login for audit trail
-- Usage: After successful authentication
-- Parameter: UserId
PRINT '-- QUERY 20: UPDATE - USER LAST LOGIN --';
-- Example: Updating UserId 1 (security user)
UPDATE [dbo].[Users]
SET [LastLoginDate] = GETDATE()
WHERE [UserId] = 1;
GO

-- ====================================================
-- STEP 10: VERIFICATION QUERIES
-- ====================================================

-- ====================================================
-- VERIFICATION 1: Check Database Created
-- ====================================================
PRINT '-- VERIFICATION: DATABASE CREATED --';
SELECT 
	DB_NAME() AS [DatabaseName],
	GETDATE() AS [CreatedAt];
GO

-- ====================================================
-- VERIFICATION 2: Check Tables Created
-- ====================================================
PRINT '-- VERIFICATION: TABLES CREATED --';
SELECT 
	TABLE_NAME AS [TableName],
	TABLE_SCHEMA AS [Schema]
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO

-- ====================================================
-- VERIFICATION 3: Check Users Inserted
-- ====================================================
PRINT '-- VERIFICATION: USERS CREATED --';
SELECT 
	[UserId],
	[Username],
	[RoleType],
	[IsActive],
	[CreatedDate]
FROM [dbo].[Users]
ORDER BY [UserId];
GO

-- ====================================================
-- VERIFICATION 4: Check Items Inserted
-- ====================================================
PRINT '-- VERIFICATION: SAMPLE ITEMS CREATED --';
SELECT 
	COUNT(*) AS [TotalItems],
	COUNT(DISTINCT [ItemCategory]) AS [Categories],
	COUNT(DISTINCT [CurrentStorageLocation]) AS [Locations]
FROM [dbo].[Items];
GO

-- ====================================================
-- VERIFICATION 5: Summary of Database
-- ====================================================
PRINT '-- VERIFICATION: DATABASE SUMMARY --';
PRINT 'Database: LostAndFoundDB';
PRINT 'Tables: 2 (Users, Items)';
PRINT 'Default Users: 2 (security, lostfound)';
PRINT 'Sample Items: 7';
PRINT 'Status: READY FOR USE';
GO

-- ====================================================
-- END OF SCRIPT
-- ====================================================
-- Summary:
-- 1. Database LostAndFoundDB created
-- 2. Users table with role-based authentication
-- 3. Items table with comprehensive fields
-- 4. Default users inserted
-- 5. Sample data for testing
-- 6. 20 sample queries provided
-- 7. Verification queries included
--
-- Next Steps:
-- 1. Execute this script in SQL Server Management Studio
-- 2. Connect to LostAndFoundDB
-- 3. Use provided queries for CRUD operations
-- 4. Connect from C# application using connection string:
--    Server=(localdb)\mssqllocaldb;Database=LostAndFoundDB;Integrated Security=true;
-- ====================================================
