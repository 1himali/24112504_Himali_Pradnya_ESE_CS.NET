# Quick Start Guide

## Getting Started in 5 Minutes

### 1. Open the Project

- Launch **Visual Studio 2026 Community Edition (Insiders)**
- Open project: `24112504_Himali_Pradnya_ESE_CS.NET.sln`
- Wait for solution to load and build

### 2. Build the Solution

```powershell
# In Visual Studio Package Manager Console
dotnet build

# Or press Ctrl+Shift+B
```

**Expected Output:** "Build successful"

### 3. Run the Application

- Press **F5** (Debug mode) or **Ctrl+F5** (Release mode)
- The Login form will appear

### 4. Login with Demo Credentials

#### Option A: Security Cabin User
- **Username:** `security`
- **Password:** `1234`
- Click **Login**

#### Option B: Lost & Found Office User
- **Username:** `lostfound`
- **Password:** `1234`
- Click **Login**

## First Time User Walkthrough

### Step 1: Explore the Dashboard

After login, you'll see:
- **Left Sidebar** - Navigation buttons (Navy Blue buttons)
- **Top Bar** - Shows your department role
- Main content area (currently empty)

### Step 2: Add Your First Item

1. Click **"Manage Items"** button on sidebar
2. Fill in the form:
   - **Item Name:** `Lost Keys`
   - **Description:** `Blue keychain with silver ring`
   - **Category:** Select `Keys`
   - **Item Colour:** `Blue`
   - **Found Location:** `Library Entrance`
   - **Date Found:** Select today's date
   - **Storage Location:** `SecurityCabin`
   - **Found By:** `John`
   - Leave other fields empty for now

3. Click **"Add Item"** (Green button)
4. Success message appears
5. Item appears in grid at bottom

### Step 3: View Items in Inventory

1. Click **"View Other Inventory"** from sidebar
2. Select location filter:
   - **All Items** - Shows everything
   - **SecurityCabin** - Items stored here
   - **LostAndFoundOffice** - Items transferred

3. Click **"Refresh"** to update

### Step 4: Claim an Item

1. Click **"Claim Items"** from sidebar
2. Search box: Leave empty to see all unclaimed items
3. Click **"Search"** button
4. Items appear in grid below

5. Click any item row to select it
6. Form auto-fills with owner info:
   - Claimed By: (auto-filled)
   - Email: (auto-filled)
   - Phone: (auto-filled)

7. Confirm verification checkbox
8. Click **"Confirm Claim"**
9. Click **"Send Acknowledgement"** to email owner

### Step 5: Logout

1. Click **"Logout"** button (Red, at bottom of sidebar)
2. Confirm logout dialog
3. Returns to Login form

## Common Tasks

### Task: Update an Item

1. Go to **Manage Items**
2. Find item in grid (scroll if needed)
3. Click the row to select it
4. Form populates with current data
5. Change any field
6. Click **"Update Item"** (Orange button)
7. Changes saved

### Task: Delete an Item

1. Go to **Manage Items**
2. Click item row to select
3. Click **"Delete Item"** (Red button)
4. Confirm in dialog
5. Item removed

### Task: Search for Specific Item

1. Go to **Manage Items**
2. Enter search term in "Item Name" field
3. Click **"Search Item"** (Blue button)
4. Grid shows matching results
5. Click **"Search Item"** again with empty field to see all

### Task: See Which Department Owns What

1. Go to **View Other Inventory**
2. Use filter dropdown:
   - **SecurityCabin** - Shows initial deposits
   - **LostAndFoundOffice** - Shows transferred items
3. Read-only view (can't edit here)

### Task: Verify Email is Valid

1. Go to **Manage Items** or **Claim Items**
2. Enter email like: `test@example.com`
3. Form validates format automatically
4. Invalid format shows error message

## Keyboard Shortcuts

| Action | Shortcut |
|--------|----------|
| Build Solution | Ctrl+Shift+B |
| Debug/Run | F5 |
| Run without Debug | Ctrl+F5 |
| Stop Debugging | Shift+F5 |
| Navigate between forms | Alt+Tab |
| Close current form | Alt+F4 |

## Troubleshooting

### Problem: Build fails with CS0246 errors

**Solution:** Make sure all `using` statements are present:
```csharp
using _24112504_Himali_Pradnya_ESE_CS.NET.Models;
using _24112504_Himali_Pradnya_ESE_CS.NET.Services;
using _24112504_Himali_Pradnya_ESE_CS.NET.Utilities;
```

### Problem: Login fails with correct credentials

**Solution:** Check that:
- Username is exactly: `security` or `lostfound`
- Password is exactly: `1234`
- No extra spaces in input

### Problem: DataGridView shows no columns

**Solution:** 
- In **View Other Inventory**, ensure you click **"Refresh"**
- Make sure items exist in the system (add some first)

### Problem: Email validation rejects valid address

**Solution:**
- Don't include angle brackets: Use `user@example.com` not `<user@example.com>`
- Domain must have at least one dot: `test@mail.com` works, `test@localhost` doesn't

### Problem: Can't select items in DataGridView

**Solution:**
- Click on the item row (not column headers)
- Make sure row number is visible on left side
- Selected row will highlight

## File Organization

```
Forms/
├── FrmLogin.cs              ← Start here (login screen)
├── FrmDashboard.cs          ← Navigation hub
├── FrmManageItems.cs        ← Main CRUD operations
├── FrmClaimItem.cs          ← Claim processing
└── FrmViewInventory.cs      ← Cross-dept viewing

Services/
├── AuthenticationService    ← User login logic
├── ItemService              ← Item CRUD logic
└── EmailService             ← Email operations

Models/
├── UserModel                ← User data structure
└── ItemModel                ← Item data structure

Utilities/
├── ValidationHelper         ← Input checks
└── SessionManager           ← User session tracking
```

## Next Steps

### To Learn More:
1. Open `README.md` for detailed documentation
2. Open `IMPLEMENTATION_GUIDE.md` for technical deep dive
3. Read inline code comments for specific logic

### To Extend the Application:
1. Add database integration (SQL Server)
2. Implement real email sending (SMTP)
3. Add image upload for items
4. Create reporting functionality
5. Add advanced search filters

### To Deploy:
1. Build in Release mode: `dotnet build --configuration Release`
2. Publish as ClickOnce or installer
3. Deploy to network or users

## Key Concepts

### What is a Role?
- **SecurityCabin:** First point of contact, deposits items
- **LostAndFoundOffice:** Central repository, transfers items

### What is Session?
- Tracks logged-in user throughout app
- Maintains username and role
- Used to show which department you're in

### What are CRUD Operations?
- **Create:** Add new item (BtnAddItem_Click)
- **Read:** View items (LoadInventoryGrid)
- **Update:** Modify item (BtnUpdateItem_Click)
- **Delete:** Remove item (BtnDeleteItem_Click)

### What is a DataGridView?
- Table showing all items
- Click row to select and load into form
- Automatically updates when data changes

## Tips for Best Usage

✅ **DO:**
- Start by adding several items to test functionality
- Use both user roles to see different views
- Try searching with partial names
- Check email validation with various formats
- Click items in grid to load their details

❌ **DON'T:**
- Close the application without logging out (optional but clean)
- Clear the Item Name field when searching (use Search button)
- Assume empty results mean no items (click Refresh)
- Mix up username/password for each role (check table above)

## Support Resources

- **Error Messages:** Read them carefully - they guide you
- **Code Comments:** Hover over functions to see what they do
- **IntelliSense:** Start typing to see available options (Ctrl+Space)
- **Documentation:** Open README.md and IMPLEMENTATION_GUIDE.md
- **Visual Studio Help:** Press F1 on any keyword

## Session Data

⚠️ **Important:** All data is stored in memory only!

- Data resets when you close the application
- To test persistence: Add items, log out (Logout button), log back in
  - Items will still be there (in same session)
- To clear all data: Close and reopen application

This is intentional for the demo. In production, use SQL Server LocalDB.

---

**You're all set!** 🚀

Start with adding an item, then explore each form to understand the workflow. Have fun!
