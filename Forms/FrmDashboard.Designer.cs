namespace _24112504_Himali_Pradnya_ESE_CS.NET.Forms
{
    partial class FrmDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Panel pnlSidebar;
        private Panel pnlTopbar;
        private Label lblDashboardTitle;
        private Button btnManageItems;
        private Button btnClaimItems;
        private Button btnViewInventory;
        private Button btnLogout;
        private Panel pnlMainContent;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            btnLogout = new Button();
            btnViewInventory = new Button();
            btnClaimItems = new Button();
            btnManageItems = new Button();
            pnlTopbar = new Panel();
            lblDashboardTitle = new Label();
            pnlMainContent = new Panel();
            pnlSidebar.SuspendLayout();
            pnlTopbar.SuspendLayout();
            SuspendLayout();

            // pnlSidebar
            pnlSidebar.BackColor = Color.MidnightBlue;
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnViewInventory);
            pnlSidebar.Controls.Add(btnClaimItems);
            pnlSidebar.Controls.Add(btnManageItems);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 70);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(220, 580);
            pnlSidebar.TabIndex = 1;

            // btnManageItems
            btnManageItems.BackColor = Color.RoyalBlue;
            btnManageItems.FlatStyle = FlatStyle.Flat;
            btnManageItems.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnManageItems.ForeColor = Color.White;
            btnManageItems.Location = new Point(10, 15);
            btnManageItems.Name = "btnManageItems";
            btnManageItems.Size = new Size(200, 45);
            btnManageItems.TabIndex = 0;
            btnManageItems.Text = "Manage Items";
            btnManageItems.UseVisualStyleBackColor = false;
            btnManageItems.Click += BtnManageItems_Click;

            // btnClaimItems
            btnClaimItems.BackColor = Color.RoyalBlue;
            btnClaimItems.FlatStyle = FlatStyle.Flat;
            btnClaimItems.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClaimItems.ForeColor = Color.White;
            btnClaimItems.Location = new Point(10, 70);
            btnClaimItems.Name = "btnClaimItems";
            btnClaimItems.Size = new Size(200, 45);
            btnClaimItems.TabIndex = 1;
            btnClaimItems.Text = "Claim Items";
            btnClaimItems.UseVisualStyleBackColor = false;
            btnClaimItems.Click += BtnClaimItems_Click;

            // btnViewInventory
            btnViewInventory.BackColor = Color.RoyalBlue;
            btnViewInventory.FlatStyle = FlatStyle.Flat;
            btnViewInventory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnViewInventory.ForeColor = Color.White;
            btnViewInventory.Location = new Point(10, 125);
            btnViewInventory.Name = "btnViewInventory";
            btnViewInventory.Size = new Size(200, 45);
            btnViewInventory.TabIndex = 2;
            btnViewInventory.Text = "View Other Inventory";
            btnViewInventory.UseVisualStyleBackColor = false;
            btnViewInventory.Click += BtnViewInventory_Click;

            // btnLogout
            btnLogout.BackColor = Color.DarkRed;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(10, 500);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(200, 45);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += BtnLogout_Click;

            // pnlTopbar
            pnlTopbar.BackColor = Color.Navy;
            pnlTopbar.Controls.Add(lblDashboardTitle);
            pnlTopbar.Dock = DockStyle.Top;
            pnlTopbar.Location = new Point(0, 0);
            pnlTopbar.Name = "pnlTopbar";
            pnlTopbar.Size = new Size(1200, 70);
            pnlTopbar.TabIndex = 0;

            // lblDashboardTitle
            lblDashboardTitle.AutoSize = true;
            lblDashboardTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblDashboardTitle.ForeColor = Color.White;
            lblDashboardTitle.Location = new Point(20, 15);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new Size(150, 37);
            lblDashboardTitle.Text = "Dashboard";

            // pnlMainContent
            pnlMainContent.BackColor = Color.WhiteSmoke;
            pnlMainContent.Dock = DockStyle.Fill;
            pnlMainContent.Location = new Point(220, 70);
            pnlMainContent.Name = "pnlMainContent";
            pnlMainContent.Size = new Size(980, 580);
            pnlMainContent.TabIndex = 2;

            // FrmDashboard
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1200, 650);
            Controls.Add(pnlMainContent);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlTopbar);
            Name = "FrmDashboard";
            Text = "Dashboard";
            WindowState = FormWindowState.Maximized;
            FormClosing += FrmDashboard_FormClosing;
            pnlSidebar.ResumeLayout(false);
            pnlTopbar.ResumeLayout(false);
            pnlTopbar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}