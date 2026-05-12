# Campus Lost & Found Management System

## Project Overview
A comprehensive Windows Forms desktop application built with C# and .NET 10 for managing lost and found items across a college campus. The system implements role-based access control and CRUD operations for inventory management.

## Project Details
- **Project Name:** 24112504_Himali_Pradnya_ESE_CS.NET
- **Technology Stack:** C#, Windows Forms (.NET 10), Visual Studio 2026 Community Edition
- **Architecture:** 3-Tier (Forms, Services, Models)

## Key Features

### 1. Authentication System
- Role-based login with two departments:
  - **SecurityCabin:** Initial item deposit location
  - **LostAndFoundOffice:** Central repository for items
- Session management for user tracking
- Secure credential validation

### 2. Item Management
- Complete CRUD operations (Create, Read, Update, Delete)
- Item categorization (Electronics, Books, Wallet, ID Card, Bag, Accessories, Keys, Others)
- Item lifecycle tracking:
  - Date Found
  - Storage Location
  - Owner Details
  - Claim Status

### 3. Inventory System
- Department-specific inventory management
- Read-only access to other department's inventory
- Advanced search and filtering capabilities
- Real-time inventory grid updates

### 4. Claim Processing
- Item claim verification with proof validation
- Email validation for claimants
- Automated acknowledgement email notifications
- Collection date tracking

### 5. Data Management
- Owner information storage (Name, Email, Phone)
- Item condition notes and documentation
- Item condition verification status
- Proof verification tracking

## Project Structure

```
24112504_Himali_Pradnya_ESE_CS.NET/
├── Forms/
│   ├── FrmLogin.cs (.Designer.cs)           # User authentication interface
│   ├── FrmDashboard.cs (.Designer.cs)       # Main navigation hub
│   ├── FrmManageItems.cs (.Designer.cs)     # CRUD operations for items
│   ├── FrmClaimItem.cs (.Designer.cs)       # Item claim processing
│   └── FrmViewInventory.cs (.Designer.cs)   # Cross-department inventory view
├── Models/
│   ├── UserModel.cs                          # User data structure
│   └── ItemModel.cs                          # Item data structure
├── Services/
│   ├── AuthenticationService.cs              # User authentication logic
│   ├── ItemService.cs                        # Item CRUD operations
│   └── EmailService.cs                       # Email validation & notifications
├── Utilities/
│   ├── ValidationHelper.cs                   # Input validation utilities
│   └── SessionManager.cs                     # User session management
├── Program.cs                                # Application entry point
└── README.md                                 # This file
```

## Form Details

### FrmLogin (900 x 550)
- **Purpose:** User authentication
- **Features:**
  - Username and password input fields
  - Role-based authentication
  - Exit application option
  - Professional Navy header with white title text
  - System password character masking

### FrmDashboard
- **Purpose:** Main navigation interface
- **Features:**
  - Left sidebar with department-specific buttons
  - Top navigation bar with user role display
  - Navigation to:
	- Manage Items
	- Claim Items
	- View Other Inventory
	- Logout

### FrmManageItems
- **Purpose:** Complete item management
- **Features:**
  - Item Details GroupBox:
	- Item name, description, category, color
	- Found location and date
	- Storage location assignment
	- Founder information
  - Owner Details GroupBox:
	- Owner name, email, phone
	- Collection date tracking
	- Proof verification status
	- Item condition notes
  - CRUD Buttons:
	- Add Item (ForestGreen)
	- Update Item (DarkOrange)
	- Delete Item (DarkRed)
	- Search Item (RoyalBlue)
  - DataGridView for inventory display

### FrmClaimItem
- **Purpose:** Item claim processing
- **Features:**
  - Item search functionality
  - Claimant information capture
  - Email and phone validation
  - Verification completion checkbox
  - Acknowledgement email sending
  - Unclaimed items display

### FrmViewInventory
- **Purpose:** Cross-department inventory viewing
- **Features:**
  - Filter by location:
	- All Items
	- SecurityCabin
	- LostAndFoundOffice
  - Read-only access to all items
  - Refresh functionality
  - Comprehensive item details display

## Data Models

### UserModel
```csharp
- UserId: int
- Username: string
- Password: string
- Role: string (SecurityCabin, LostAndFoundOffice)
- Email: string
- IsActive: bool
- CreatedDate: DateTime
```

### ItemModel
```csharp
- ItemId: int
- ItemName: string
- Description: string
- Category: string
- ItemColor: string
- FoundLocation: string
- DateFound: DateTime
- StorageLocation: string
- FoundBy: string
- IsClaimed: bool
- OwnerName: string
- OwnerEmail: string
- OwnerPhone: string
- CollectionDate: DateTime?
- ProofVerified: bool
- ConditionNotes: string
- CreatedDate: DateTime
- CreatedBy: string
- ModifiedDate: DateTime?
- ModifiedBy: string
```

## Services

### AuthenticationService
- `Authenticate(username, password)` - Validates user credentials
- `ValidateCredentials(username, password)` - Checks credential format

### ItemService
- `AddItem(item, currentUser)` - Creates new item
- `UpdateItem(item, currentUser)` - Modifies existing item
- `DeleteItem(itemId)` - Removes item
- `GetItemById(itemId)` - Retrieves specific item
- `GetItemsByLocation(location)` - Filters by storage location
- `SearchItems(searchTerm)` - Text-based search
- `GetAllItems()` - Retrieves all items
- `ClaimItem(itemId, claimedBy, claimDate)` - Marks item as claimed
- `GetUnclaimedItemsOlderThanDays(days)` - Finds old unclaimed items

### EmailService
- `IsValidEmail(email)` - Email format validation
- `SendAcknowledgementEmail(toEmail, itemName, ownerName)` - Sends claim confirmation
- `SendItemFoundNotification(toEmail, itemName)` - Notifies about found items

## Utilities

### ValidationHelper
- Item name, description, and owner name validation
- Email and phone number validation
- Category and storage location validation
- Date validation (ensures past dates)
- UI notification methods

### SessionManager
- Maintains current user session
- Tracks login status and time
- Role-based user type checking
- Session initialization and termination

## UI Design Specifications

### Color Scheme
- **Primary:** Navy (#000080) - Headers
- **Secondary:** RoyalBlue (#4169E1) - Sidebar buttons
- **Success:** ForestGreen (#228B22) - Add operations
- **Warning:** DarkOrange (#FF8C00) - Update operations
- **Danger:** DarkRed (#8B0000) - Delete/Logout operations
- **Background:** WhiteSmoke (#F5F5F5)

### Typography
- **Font:** Segoe UI
- **Titles:** 16-18pt, Bold, White
- **Labels:** 10-11pt
- **Controls:** 10pt

### Layout Standards
- Fixed dialog borders (non-resizable main forms maintain aspect)
- Maximized window state for workspace forms
- Docked panels for consistent navigation
- Professional spacing (20-30px margins)
- FlatStyle buttons with no visual themes
- Full-row selection in DataGridViews

## Usage Guide

### Login
1. Start the application
2. Enter demo credentials:
   - Username: `security` or `lostfound`
   - Password: `1234`
3. Click Login to access the dashboard

### Managing Items
1. Click "Manage Items" from dashboard
2. Fill in item details including name, description, category, and found location
3. Click "Add Item" to create new entry
4. Select item from grid and click "Update" or "Delete" to modify

### Claiming Items
1. Click "Claim Items" from dashboard
2. Search for item by name
3. Fill in claimant details (name, email, phone)
4. Complete verification checkbox
5. Click "Confirm Claim"
6. Click "Send Acknowledgement" to notify claimant

### Viewing Inventory
1. Click "View Other Inventory" from dashboard
2. Select location filter (SecurityCabin or LostAndFoundOffice)
3. Click "Refresh" to update list
4. View items in read-only mode

## Technical Implementation

### Architecture
- **3-Tier Design:** Separation of UI, Business Logic, and Data Access
- **Service Layer:** Centralized business logic and data operations
- **Model Layer:** Data structure definitions
- **Mock Database:** In-memory list for demonstration (can be replaced with SQL Server)

### Design Patterns
- **MVC Pattern:** Separation of concerns
- **Singleton Pattern:** SessionManager for global state
- **Factory Pattern:** Service instantiation
- **Utility Classes:** Static methods for common operations

### Data Persistence
- Currently uses in-memory lists (suitable for demo)
- Can be easily extended to use SQL Server LocalDB
- Service layer abstraction allows database swap

## Security Considerations

### Current Implementation
- Basic authentication with hardcoded users (demo only)
- In-memory session management
- Email format validation
- Input validation on all user entries

### Production Recommendations
- Implement SQL Server with encrypted passwords
- Add role-based authorization checks
- Implement audit logging
- Add email verification for confirmations
- Use secure session tokens
- Implement database backup strategies

## Future Enhancements

1. **Database Integration**
   - SQL Server LocalDB migration
   - Persistent storage
   - Query optimization

2. **Advanced Features**
   - Item image storage and display
   - Automatic email notifications
   - Reporting and analytics
   - Item transfer between departments
   - Multi-day hold period enforcement

3. **UI Improvements**
   - Export to PDF/Excel
   - Advanced search filters
   - Item history tracking
   - Dashboard statistics

4. **Security**
   - Two-factor authentication
   - Audit trail logging
   - Role-based access control enhancements
   - Password encryption

## System Requirements

- **OS:** Windows 10 or later
- **.NET:** .NET 10
- **IDE:** Visual Studio 2026 Community Edition (or later)
- **Database:** SQL Server LocalDB (optional for current version)

## Building and Running

### Build
```powershell
dotnet build
```

### Run
```powershell
dotnet run
```

### Debug
- Open in Visual Studio
- Set FrmLogin as startup form
- Press F5 to debug

## Test Credentials

| Username | Password | Role |
|----------|----------|------|
| security | 1234 | SecurityCabin |
| lostfound | 1234 | LostAndFoundOffice |

## Notes

- The system uses mock data stored in memory
- All data is lost when the application closes
- Email notifications are logged to console in current version
- Service methods can be easily extended for database operations
- Validation helpers include comprehensive input checking

## Author
- **Project:** 24112504_Himali_Pradnya_ESE_CS.NET
- **Created:** 2024
- **Environment:** Visual Studio 2026 Insiders Community Edition

## License
Educational Project - Campus Lost & Found Management System

---

For questions or issues, please refer to the inline code documentation and method summaries throughout the project.
