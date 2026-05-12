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
    public partial class FrmViewInventory : Form
    {
        public FrmViewInventory()
        {
            InitializeComponent();
            LoadInventory();
        }

        private void LoadInventory()
        {
            RefreshInventoryGrid();
        }

        private void RefreshInventoryGrid()
        {
            dgvOtherInventory.DataSource = null;
            string selectedLocation = cmbInventoryFilter.SelectedItem?.ToString();

            List<object> itemsToDisplay = new List<object>();

            if (selectedLocation == "All Items")
            {
                itemsToDisplay = new List<object>(ItemService.GetAllItems());
            }
            else if (selectedLocation == "SecurityCabin")
            {
                itemsToDisplay = new List<object>(ItemService.GetItemsByLocation("SecurityCabin"));
            }
            else if (selectedLocation == "LostAndFoundOffice")
            {
                itemsToDisplay = new List<object>(ItemService.GetItemsByLocation("LostAndFoundOffice"));
            }

            dgvOtherInventory.DataSource = itemsToDisplay;

            if (dgvOtherInventory.Columns.Count > 0)
            {
                dgvOtherInventory.Columns["ItemId"].Width = 60;
                dgvOtherInventory.Columns["ItemName"].Width = 100;
                dgvOtherInventory.Columns["Category"].Width = 80;
                dgvOtherInventory.Columns["StorageLocation"].Width = 120;
                dgvOtherInventory.Columns["IsClaimed"].Width = 80;
            }
        }

        private void CmbInventoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshInventoryGrid();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            RefreshInventoryGrid();
        }
    }
}
