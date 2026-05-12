namespace _24112504_Himali_Pradnya_ESE_CS.NET.Forms
{
    partial class FrmViewInventory
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblInventoryTitle;
        private Panel pnlFilter;
        private Label lblInventoryFilter;
        private ComboBox cmbInventoryFilter;
        private Button btnRefresh;
        private DataGridView dgvOtherInventory;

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
            pnlHeader = new Panel();
            lblInventoryTitle = new Label();
            pnlFilter = new Panel();
            lblInventoryFilter = new Label();
            cmbInventoryFilter = new ComboBox();
            btnRefresh = new Button();
            dgvOtherInventory = new DataGridView();

            pnlHeader.SuspendLayout();
            pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOtherInventory).BeginInit();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.Navy;
            pnlHeader.Controls.Add(lblInventoryTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 70;
            pnlHeader.Name = "pnlHeader";

            // lblInventoryTitle
            lblInventoryTitle.AutoSize = true;
            lblInventoryTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblInventoryTitle.ForeColor = Color.White;
            lblInventoryTitle.Location = new Point(20, 15);
            lblInventoryTitle.Name = "lblInventoryTitle";
            lblInventoryTitle.Size = new Size(250, 37);
            lblInventoryTitle.Text = "View Other Inventory";

            // pnlFilter
            pnlFilter.BackColor = Color.WhiteSmoke;
            pnlFilter.Controls.Add(lblInventoryFilter);
            pnlFilter.Controls.Add(cmbInventoryFilter);
            pnlFilter.Controls.Add(btnRefresh);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Height = 80;
            pnlFilter.Name = "pnlFilter";

            // lblInventoryFilter
            lblInventoryFilter.AutoSize = true;
            lblInventoryFilter.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblInventoryFilter.Location = new Point(20, 15);
            lblInventoryFilter.Name = "lblInventoryFilter";
            lblInventoryFilter.Size = new Size(150, 25);
            lblInventoryFilter.Text = "Filter by Location:";

            // cmbInventoryFilter
            cmbInventoryFilter.Font = new Font("Segoe UI", 11F);
            cmbInventoryFilter.Items.AddRange(new object[] { "All Items", "SecurityCabin", "LostAndFoundOffice" });
            cmbInventoryFilter.Location = new Point(200, 12);
            cmbInventoryFilter.Name = "cmbInventoryFilter";
            cmbInventoryFilter.Size = new Size(250, 32);
            cmbInventoryFilter.TabIndex = 0;
            cmbInventoryFilter.SelectedIndex = 0;
            cmbInventoryFilter.SelectedIndexChanged += CmbInventoryFilter_SelectedIndexChanged;

            // btnRefresh
            btnRefresh.BackColor = Color.RoyalBlue;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(470, 12);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 35);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += BtnRefresh_Click;

            // dgvOtherInventory
            dgvOtherInventory.AllowUserToAddRows = false;
            dgvOtherInventory.AllowUserToDeleteRows = false;
            dgvOtherInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOtherInventory.BackgroundColor = Color.White;
            dgvOtherInventory.BorderStyle = BorderStyle.Fixed3D;
            dgvOtherInventory.Dock = DockStyle.Fill;
            dgvOtherInventory.Location = new Point(0, 150);
            dgvOtherInventory.Name = "dgvOtherInventory";
            dgvOtherInventory.ReadOnly = true;
            dgvOtherInventory.RowHeadersVisible = false;
            dgvOtherInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOtherInventory.Size = new Size(1000, 500);
            dgvOtherInventory.TabIndex = 1;

            // FrmViewInventory
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1000, 650);
            Controls.Add(dgvOtherInventory);
            Controls.Add(pnlFilter);
            Controls.Add(pnlHeader);
            Name = "FrmViewInventory";
            Text = "View Other Inventory";
            WindowState = FormWindowState.Maximized;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOtherInventory).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}