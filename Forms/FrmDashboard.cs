using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using _24112504_Himali_Pradnya_ESE_CS.NET.Utilities;

namespace _24112504_Himali_Pradnya_ESE_CS.NET.Forms
{
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();
            LoadUserRole();
        }

        private void LoadUserRole()
        {
            string userRole = SessionManager.GetUserRole();
            lblDashboardTitle.Text = $"Dashboard - {userRole}";
        }

        private void BtnManageItems_Click(object sender, EventArgs e)
        {
            FrmManageItems frmManageItems = new FrmManageItems();
            frmManageItems.Show();
        }

        private void BtnClaimItems_Click(object sender, EventArgs e)
        {
            FrmClaimItem frmClaimItem = new FrmClaimItem();
            frmClaimItem.Show();
        }

        private void BtnViewInventory_Click(object sender, EventArgs e)
        {
            FrmViewInventory frmViewInventory = new FrmViewInventory();
            frmViewInventory.Show();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                SessionManager.EndSession();
                FrmLogin loginForm = new FrmLogin();
                loginForm.Show();
                this.Close();
            }
        }

        private void FrmDashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (SessionManager.IsLoggedIn)
            {
                SessionManager.EndSession();
            }
        }
    }
}
