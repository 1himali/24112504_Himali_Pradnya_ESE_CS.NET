using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using _24112504_Himali_Pradnya_ESE_CS.NET.Models;
using _24112504_Himali_Pradnya_ESE_CS.NET.Services;
using _24112504_Himali_Pradnya_ESE_CS.NET.Utilities;

namespace _24112504_Himali_Pradnya_ESE_CS.NET.Forms
{
    public partial class FrmManageItems : Form
    {
        private int selectedItemId = 0;

        public FrmManageItems()
        {
            InitializeComponent();
            LoadInventoryGrid();
        }

        private void LoadInventoryGrid()
        {
            dgvInventory.DataSource = null;
            var items = ItemService.GetAllItems();
            dgvInventory.DataSource = items;
            dgvInventory.Columns["ItemId"].Width = 50;
            dgvInventory.Columns["ItemName"].Width = 100;
            dgvInventory.Columns["Category"].Width = 80;
            dgvInventory.Columns["IsClaimed"].Width = 80;
        }

        private void BtnAddItem_Click(object sender, EventArgs e)
        {
            if (!ValidateItemForm())
                return;

            var item = new ItemModel
            {
                ItemName = txtItemName.Text.Trim(),
                Description = txtItemDescription.Text.Trim(),
                Category = cmbItemCategory.SelectedItem?.ToString() ?? "Others",
                ItemColor = txtItemColor.Text.Trim(),
                FoundLocation = txtFoundLocation.Text.Trim(),
                DateFound = dtpDateFound.Value,
                StorageLocation = cmbStorageLocation.SelectedItem?.ToString() ?? "SecurityCabin",
                FoundBy = txtFoundBy.Text.Trim(),
                IsClaimed = chkIsClaimed.Checked,
                OwnerName = txtOwnerName.Text.Trim(),
                OwnerEmail = txtOwnerEmail.Text.Trim(),
                OwnerPhone = txtOwnerPhone.Text.Trim(),
                CollectionDate = chkProofVerified.Checked ? dtpCollectionDate.Value : null,
                ProofVerified = chkProofVerified.Checked,
                ConditionNotes = txtConditionNotes.Text.Trim()
            };

            if (ItemService.AddItem(item, SessionManager.GetUsername()))
            {
                ValidationHelper.ShowSuccessMessage("Item added successfully!");
                ClearForm();
                LoadInventoryGrid();
            }
            else
            {
                ValidationHelper.ShowValidationError("Failed to add item.");
            }
        }

        private void BtnUpdateItem_Click(object sender, EventArgs e)
        {
            if (selectedItemId == 0)
            {
                ValidationHelper.ShowValidationError("Please select an item to update.");
                return;
            }

            if (!ValidateItemForm())
                return;

            var item = ItemService.GetItemById(selectedItemId);
            if (item == null)
            {
                ValidationHelper.ShowValidationError("Item not found.");
                return;
            }

            item.ItemName = txtItemName.Text.Trim();
            item.Description = txtItemDescription.Text.Trim();
            item.Category = cmbItemCategory.SelectedItem?.ToString() ?? "Others";
            item.ItemColor = txtItemColor.Text.Trim();
            item.FoundLocation = txtFoundLocation.Text.Trim();
            item.DateFound = dtpDateFound.Value;
            item.StorageLocation = cmbStorageLocation.SelectedItem?.ToString() ?? "SecurityCabin";
            item.FoundBy = txtFoundBy.Text.Trim();
            item.IsClaimed = chkIsClaimed.Checked;
            item.OwnerName = txtOwnerName.Text.Trim();
            item.OwnerEmail = txtOwnerEmail.Text.Trim();
            item.OwnerPhone = txtOwnerPhone.Text.Trim();
            item.CollectionDate = chkProofVerified.Checked ? dtpCollectionDate.Value : null;
            item.ProofVerified = chkProofVerified.Checked;
            item.ConditionNotes = txtConditionNotes.Text.Trim();

            if (ItemService.UpdateItem(item, SessionManager.GetUsername()))
            {
                ValidationHelper.ShowSuccessMessage("Item updated successfully!");
                ClearForm();
                LoadInventoryGrid();
            }
            else
            {
                ValidationHelper.ShowValidationError("Failed to update item.");
            }
        }

        private void BtnDeleteItem_Click(object sender, EventArgs e)
        {
            if (selectedItemId == 0)
            {
                ValidationHelper.ShowValidationError("Please select an item to delete.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this item?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                if (ItemService.DeleteItem(selectedItemId))
                {
                    ValidationHelper.ShowSuccessMessage("Item deleted successfully!");
                    ClearForm();
                    LoadInventoryGrid();
                }
                else
                {
                    ValidationHelper.ShowValidationError("Failed to delete item.");
                }
            }
        }

        private void BtnSearchItem_Click(object sender, EventArgs e)
        {
            string searchTerm = txtItemName.Text.Trim();
            var results = ItemService.SearchItems(searchTerm);
            dgvInventory.DataSource = null;
            dgvInventory.DataSource = results;
        }

        private bool ValidateItemForm()
        {
            if (!ValidationHelper.IsValidItemName(txtItemName.Text))
            {
                ValidationHelper.ShowValidationError("Item name must be at least 3 characters.");
                return false;
            }

            if (!ValidationHelper.IsValidDescription(txtItemDescription.Text))
            {
                ValidationHelper.ShowValidationError("Description must be at least 5 characters.");
                return false;
            }

            if (cmbItemCategory.SelectedItem == null)
            {
                ValidationHelper.ShowValidationError("Please select a category.");
                return false;
            }

            if (!ValidationHelper.IsValidPastDate(dtpDateFound.Value))
            {
                ValidationHelper.ShowValidationError("Date found cannot be in the future.");
                return false;
            }

            if (cmbStorageLocation.SelectedItem == null)
            {
                ValidationHelper.ShowValidationError("Please select a storage location.");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtOwnerEmail.Text) && !ValidationHelper.IsValidOwnerEmail(txtOwnerEmail.Text))
            {
                ValidationHelper.ShowValidationError("Please enter a valid email address.");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtOwnerPhone.Text) && !ValidationHelper.IsValidPhoneNumber(txtOwnerPhone.Text))
            {
                ValidationHelper.ShowValidationError("Please enter a valid phone number (at least 10 digits).");
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            selectedItemId = 0;
            txtItemName.Clear();
            txtItemDescription.Clear();
            cmbItemCategory.SelectedIndex = -1;
            txtItemColor.Clear();
            txtFoundLocation.Clear();
            dtpDateFound.Value = DateTime.Now;
            cmbStorageLocation.SelectedIndex = -1;
            txtFoundBy.Clear();
            chkIsClaimed.Checked = false;
            txtOwnerName.Clear();
            txtOwnerEmail.Clear();
            txtOwnerPhone.Clear();
            dtpCollectionDate.Value = DateTime.Now;
            chkProofVerified.Checked = false;
            txtConditionNotes.Clear();
        }

        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvInventory.Rows[e.RowIndex];
                selectedItemId = (int)row.Cells["ItemId"].Value;
                var item = ItemService.GetItemById(selectedItemId);

                if (item != null)
                {
                    txtItemName.Text = item.ItemName;
                    txtItemDescription.Text = item.Description;
                    cmbItemCategory.SelectedItem = item.Category;
                    txtItemColor.Text = item.ItemColor;
                    txtFoundLocation.Text = item.FoundLocation;
                    dtpDateFound.Value = item.DateFound;
                    cmbStorageLocation.SelectedItem = item.StorageLocation;
                    txtFoundBy.Text = item.FoundBy;
                    chkIsClaimed.Checked = item.IsClaimed;
                    txtOwnerName.Text = item.OwnerName;
                    txtOwnerEmail.Text = item.OwnerEmail;
                    txtOwnerPhone.Text = item.OwnerPhone;
                    dtpCollectionDate.Value = item.CollectionDate ?? DateTime.Now;
                    chkProofVerified.Checked = item.ProofVerified;
                    txtConditionNotes.Text = item.ConditionNotes;
                }
            }
        }
    }
}
