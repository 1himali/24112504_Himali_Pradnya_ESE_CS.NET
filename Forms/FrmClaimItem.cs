using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using _24112504_Himali_Pradnya_ESE_CS.NET.Services;
using _24112504_Himali_Pradnya_ESE_CS.NET.Utilities;

namespace _24112504_Himali_Pradnya_ESE_CS.NET.Forms
{
    public partial class FrmClaimItem : Form
    {
        private int selectedItemId = 0;

        public FrmClaimItem()
        {
            InitializeComponent();
            LoadUnclaimedItems();
        }

        private void LoadUnclaimedItems()
        {
            dgvClaimItems.DataSource = null;
            var items = ItemService.GetAllItems();
            var unclaimedItems = items.FindAll(i => !i.IsClaimed);
            dgvClaimItems.DataSource = unclaimedItems;
        }

        private void BtnSearchClaim_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearchItem.Text.Trim();
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                LoadUnclaimedItems();
                return;
            }

            var items = ItemService.SearchItems(searchTerm);
            var unclaimedItems = items.FindAll(i => !i.IsClaimed);
            dgvClaimItems.DataSource = null;
            dgvClaimItems.DataSource = unclaimedItems;
        }

        private void BtnConfirmClaim_Click(object sender, EventArgs e)
        {
            if (selectedItemId == 0)
            {
                ValidationHelper.ShowValidationError("Please select an item from the list.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtClaimedBy.Text))
            {
                ValidationHelper.ShowValidationError("Please enter the claimant name.");
                return;
            }

            if (!ValidationHelper.IsValidOwnerEmail(txtClaimEmail.Text))
            {
                ValidationHelper.ShowValidationError("Please enter a valid email address.");
                return;
            }

            if (!ValidationHelper.IsValidPhoneNumber(txtClaimPhone.Text))
            {
                ValidationHelper.ShowValidationError("Please enter a valid phone number.");
                return;
            }

            if (!chkVerificationCompleted.Checked)
            {
                ValidationHelper.ShowValidationError("Please confirm verification has been completed.");
                return;
            }

            if (ItemService.ClaimItem(selectedItemId, txtClaimedBy.Text.Trim(), dtpClaimDate.Value))
            {
                ValidationHelper.ShowSuccessMessage("Item claim confirmed successfully!");
                ClearForm();
                LoadUnclaimedItems();
            }
            else
            {
                ValidationHelper.ShowValidationError("Failed to confirm claim.");
            }
        }

        private void BtnSendAcknowledgement_Click(object sender, EventArgs e)
        {
            if (selectedItemId == 0)
            {
                ValidationHelper.ShowValidationError("Please select an item.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtClaimEmail.Text))
            {
                ValidationHelper.ShowValidationError("Please enter an email address.");
                return;
            }

            var item = ItemService.GetItemById(selectedItemId);
            if (item == null)
            {
                ValidationHelper.ShowValidationError("Item not found.");
                return;
            }

            if (EmailService.SendAcknowledgementEmail(txtClaimEmail.Text.Trim(), item.ItemName, txtClaimedBy.Text.Trim()))
            {
                ValidationHelper.ShowSuccessMessage("Acknowledgement email sent successfully!");
            }
            else
            {
                ValidationHelper.ShowValidationError("Failed to send acknowledgement email.");
            }
        }

        private void ClearForm()
        {
            selectedItemId = 0;
            txtSearchItem.Clear();
            txtClaimedBy.Clear();
            txtClaimEmail.Clear();
            txtClaimPhone.Clear();
            dtpClaimDate.Value = DateTime.Now;
            chkVerificationCompleted.Checked = false;
        }

        private void dgvClaimItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvClaimItems.Rows[e.RowIndex];
                selectedItemId = (int)row.Cells["ItemId"].Value;
                var item = ItemService.GetItemById(selectedItemId);

                if (item != null)
                {
                    txtClaimedBy.Text = item.OwnerName;
                    txtClaimEmail.Text = item.OwnerEmail;
                    txtClaimPhone.Text = item.OwnerPhone;
                    dtpClaimDate.Value = DateTime.Now;
                    chkVerificationCompleted.Checked = false;
                }
            }
        }
    }
}
