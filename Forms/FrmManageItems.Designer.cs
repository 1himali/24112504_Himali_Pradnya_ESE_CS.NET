namespace _24112504_Himali_Pradnya_ESE_CS.NET.Forms
{
    partial class FrmManageItems
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // Form Controls
        private Panel pnlHeader;
        private Label lblManageItemsTitle;
        private GroupBox grpItemDetails;
        private Label lblItemName;
        private TextBox txtItemName;
        private Label lblDescription;
        private TextBox txtItemDescription;
        private Label lblCategory;
        private ComboBox cmbItemCategory;
        private Label lblItemColor;
        private TextBox txtItemColor;
        private Label lblFoundLocation;
        private TextBox txtFoundLocation;
        private Label lblDateFound;
        private DateTimePicker dtpDateFound;
        private Label lblStorageLocation;
        private ComboBox cmbStorageLocation;
        private Label lblFoundBy;
        private TextBox txtFoundBy;
        private CheckBox chkIsClaimed;

        private GroupBox grpOwnerDetails;
        private Label lblOwnerName;
        private TextBox txtOwnerName;
        private Label lblOwnerEmail;
        private TextBox txtOwnerEmail;
        private Label lblOwnerPhone;
        private TextBox txtOwnerPhone;
        private Label lblCollectionDate;
        private DateTimePicker dtpCollectionDate;
        private CheckBox chkProofVerified;
        private Label lblConditionNotes;
        private TextBox txtConditionNotes;

        private Button btnAddItem;
        private Button btnUpdateItem;
        private Button btnDeleteItem;
        private Button btnSearchItem;

        private DataGridView dgvInventory;
        private Panel pnlButtons;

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
            lblManageItemsTitle = new Label();
            grpItemDetails = new GroupBox();
            lblItemName = new Label();
            txtItemName = new TextBox();
            lblDescription = new Label();
            txtItemDescription = new TextBox();
            lblCategory = new Label();
            cmbItemCategory = new ComboBox();
            lblItemColor = new Label();
            txtItemColor = new TextBox();
            lblFoundLocation = new Label();
            txtFoundLocation = new TextBox();
            lblDateFound = new Label();
            dtpDateFound = new DateTimePicker();
            lblStorageLocation = new Label();
            cmbStorageLocation = new ComboBox();
            lblFoundBy = new Label();
            txtFoundBy = new TextBox();
            chkIsClaimed = new CheckBox();

            grpOwnerDetails = new GroupBox();
            lblOwnerName = new Label();
            txtOwnerName = new TextBox();
            lblOwnerEmail = new Label();
            txtOwnerEmail = new TextBox();
            lblOwnerPhone = new Label();
            txtOwnerPhone = new TextBox();
            lblCollectionDate = new Label();
            dtpCollectionDate = new DateTimePicker();
            chkProofVerified = new CheckBox();
            lblConditionNotes = new Label();
            txtConditionNotes = new TextBox();

            pnlButtons = new Panel();
            btnAddItem = new Button();
            btnUpdateItem = new Button();
            btnDeleteItem = new Button();
            btnSearchItem = new Button();

            dgvInventory = new DataGridView();

            pnlHeader.SuspendLayout();
            grpItemDetails.SuspendLayout();
            grpOwnerDetails.SuspendLayout();
            pnlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).BeginInit();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.Navy;
            pnlHeader.Controls.Add(lblManageItemsTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 70;
            pnlHeader.Name = "pnlHeader";

            // lblManageItemsTitle
            lblManageItemsTitle.AutoSize = true;
            lblManageItemsTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblManageItemsTitle.ForeColor = Color.White;
            lblManageItemsTitle.Location = new Point(20, 15);
            lblManageItemsTitle.Name = "lblManageItemsTitle";
            lblManageItemsTitle.Size = new Size(400, 37);
            lblManageItemsTitle.Text = "Manage Lost & Found Items";

            // grpItemDetails
            grpItemDetails.Controls.Add(lblItemName);
            grpItemDetails.Controls.Add(txtItemName);
            grpItemDetails.Controls.Add(lblDescription);
            grpItemDetails.Controls.Add(txtItemDescription);
            grpItemDetails.Controls.Add(lblCategory);
            grpItemDetails.Controls.Add(cmbItemCategory);
            grpItemDetails.Controls.Add(lblItemColor);
            grpItemDetails.Controls.Add(txtItemColor);
            grpItemDetails.Controls.Add(lblFoundLocation);
            grpItemDetails.Controls.Add(txtFoundLocation);
            grpItemDetails.Controls.Add(lblDateFound);
            grpItemDetails.Controls.Add(dtpDateFound);
            grpItemDetails.Controls.Add(lblStorageLocation);
            grpItemDetails.Controls.Add(cmbStorageLocation);
            grpItemDetails.Controls.Add(lblFoundBy);
            grpItemDetails.Controls.Add(txtFoundBy);
            grpItemDetails.Controls.Add(chkIsClaimed);
            grpItemDetails.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpItemDetails.Location = new Point(20, 80);
            grpItemDetails.Name = "grpItemDetails";
            grpItemDetails.Size = new Size(700, 280);
            grpItemDetails.TabIndex = 1;
            grpItemDetails.TabStop = false;
            grpItemDetails.Text = "Item Details";

            // lblItemName
            lblItemName.AutoSize = true;
            lblItemName.Font = new Font("Segoe UI", 10F);
            lblItemName.Location = new Point(20, 40);
            lblItemName.Name = "lblItemName";
            lblItemName.Size = new Size(80, 23);
            lblItemName.Text = "Item Name";

            // txtItemName
            txtItemName.Font = new Font("Segoe UI", 10F);
            txtItemName.Location = new Point(150, 35);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(200, 30);
            txtItemName.TabIndex = 0;

            // lblDescription
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.Location = new Point(20, 85);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(90, 23);
            lblDescription.Text = "Description";

            // txtItemDescription
            txtItemDescription.Font = new Font("Segoe UI", 10F);
            txtItemDescription.Location = new Point(150, 75);
            txtItemDescription.Multiline = true;
            txtItemDescription.Name = "txtItemDescription";
            txtItemDescription.Size = new Size(200, 60);
            txtItemDescription.TabIndex = 1;

            // lblCategory
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 10F);
            lblCategory.Location = new Point(20, 165);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(75, 23);
            lblCategory.Text = "Category";

            // cmbItemCategory
            cmbItemCategory.Font = new Font("Segoe UI", 10F);
            cmbItemCategory.Items.AddRange(new object[] { "Electronics", "Books", "Wallet", "ID Card", "Bag", "Accessories", "Keys", "Others" });
            cmbItemCategory.Location = new Point(150, 160);
            cmbItemCategory.Name = "cmbItemCategory";
            cmbItemCategory.Size = new Size(200, 31);
            cmbItemCategory.TabIndex = 2;

            // lblItemColor
            lblItemColor.AutoSize = true;
            lblItemColor.Font = new Font("Segoe UI", 10F);
            lblItemColor.Location = new Point(20, 220);
            lblItemColor.Name = "lblItemColor";
            lblItemColor.Size = new Size(90, 23);
            lblItemColor.Text = "Item Colour";

            // txtItemColor
            txtItemColor.Font = new Font("Segoe UI", 10F);
            txtItemColor.Location = new Point(150, 215);
            txtItemColor.Name = "txtItemColor";
            txtItemColor.Size = new Size(200, 30);
            txtItemColor.TabIndex = 3;

            // lblFoundLocation
            lblFoundLocation.AutoSize = true;
            lblFoundLocation.Font = new Font("Segoe UI", 10F);
            lblFoundLocation.Location = new Point(420, 40);
            lblFoundLocation.Name = "lblFoundLocation";
            lblFoundLocation.Size = new Size(120, 23);
            lblFoundLocation.Text = "Found Location";

            // txtFoundLocation
            txtFoundLocation.Font = new Font("Segoe UI", 10F);
            txtFoundLocation.Location = new Point(550, 35);
            txtFoundLocation.Name = "txtFoundLocation";
            txtFoundLocation.Size = new Size(140, 30);
            txtFoundLocation.TabIndex = 4;

            // lblDateFound
            lblDateFound.AutoSize = true;
            lblDateFound.Font = new Font("Segoe UI", 10F);
            lblDateFound.Location = new Point(420, 90);
            lblDateFound.Name = "lblDateFound";
            lblDateFound.Size = new Size(90, 23);
            lblDateFound.Text = "Date Found";

            // dtpDateFound
            dtpDateFound.Font = new Font("Segoe UI", 10F);
            dtpDateFound.Location = new Point(550, 85);
            dtpDateFound.Name = "dtpDateFound";
            dtpDateFound.Size = new Size(140, 30);
            dtpDateFound.TabIndex = 5;

            // lblStorageLocation
            lblStorageLocation.AutoSize = true;
            lblStorageLocation.Font = new Font("Segoe UI", 10F);
            lblStorageLocation.Location = new Point(420, 140);
            lblStorageLocation.Name = "lblStorageLocation";
            lblStorageLocation.Size = new Size(130, 23);
            lblStorageLocation.Text = "Storage Location";

            // cmbStorageLocation
            cmbStorageLocation.Font = new Font("Segoe UI", 10F);
            cmbStorageLocation.Items.AddRange(new object[] { "SecurityCabin", "LostAndFoundOffice" });
            cmbStorageLocation.Location = new Point(550, 135);
            cmbStorageLocation.Name = "cmbStorageLocation";
            cmbStorageLocation.Size = new Size(140, 31);
            cmbStorageLocation.TabIndex = 6;

            // lblFoundBy
            lblFoundBy.AutoSize = true;
            lblFoundBy.Font = new Font("Segoe UI", 10F);
            lblFoundBy.Location = new Point(420, 190);
            lblFoundBy.Name = "lblFoundBy";
            lblFoundBy.Size = new Size(70, 23);
            lblFoundBy.Text = "Found By";

            // txtFoundBy
            txtFoundBy.Font = new Font("Segoe UI", 10F);
            txtFoundBy.Location = new Point(550, 185);
            txtFoundBy.Name = "txtFoundBy";
            txtFoundBy.Size = new Size(140, 30);
            txtFoundBy.TabIndex = 7;

            // chkIsClaimed
            chkIsClaimed.AutoSize = true;
            chkIsClaimed.Font = new Font("Segoe UI", 10F);
            chkIsClaimed.Location = new Point(420, 240);
            chkIsClaimed.Name = "chkIsClaimed";
            chkIsClaimed.Size = new Size(130, 27);
            chkIsClaimed.TabIndex = 8;
            chkIsClaimed.Text = "Item Claimed?";

            // grpOwnerDetails
            grpOwnerDetails.Controls.Add(lblOwnerName);
            grpOwnerDetails.Controls.Add(txtOwnerName);
            grpOwnerDetails.Controls.Add(lblOwnerEmail);
            grpOwnerDetails.Controls.Add(txtOwnerEmail);
            grpOwnerDetails.Controls.Add(lblOwnerPhone);
            grpOwnerDetails.Controls.Add(txtOwnerPhone);
            grpOwnerDetails.Controls.Add(lblCollectionDate);
            grpOwnerDetails.Controls.Add(dtpCollectionDate);
            grpOwnerDetails.Controls.Add(chkProofVerified);
            grpOwnerDetails.Controls.Add(lblConditionNotes);
            grpOwnerDetails.Controls.Add(txtConditionNotes);
            grpOwnerDetails.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpOwnerDetails.Location = new Point(20, 370);
            grpOwnerDetails.Name = "grpOwnerDetails";
            grpOwnerDetails.Size = new Size(700, 220);
            grpOwnerDetails.TabIndex = 2;
            grpOwnerDetails.TabStop = false;
            grpOwnerDetails.Text = "Owner Details";

            // lblOwnerName
            lblOwnerName.AutoSize = true;
            lblOwnerName.Font = new Font("Segoe UI", 10F);
            lblOwnerName.Location = new Point(20, 40);
            lblOwnerName.Name = "lblOwnerName";
            lblOwnerName.Size = new Size(100, 23);
            lblOwnerName.Text = "Owner Name";

            // txtOwnerName
            txtOwnerName.Font = new Font("Segoe UI", 10F);
            txtOwnerName.Location = new Point(150, 35);
            txtOwnerName.Name = "txtOwnerName";
            txtOwnerName.Size = new Size(200, 30);
            txtOwnerName.TabIndex = 9;

            // lblOwnerEmail
            lblOwnerEmail.AutoSize = true;
            lblOwnerEmail.Font = new Font("Segoe UI", 10F);
            lblOwnerEmail.Location = new Point(20, 90);
            lblOwnerEmail.Name = "lblOwnerEmail";
            lblOwnerEmail.Size = new Size(100, 23);
            lblOwnerEmail.Text = "Owner Email";

            // txtOwnerEmail
            txtOwnerEmail.Font = new Font("Segoe UI", 10F);
            txtOwnerEmail.Location = new Point(150, 85);
            txtOwnerEmail.Name = "txtOwnerEmail";
            txtOwnerEmail.Size = new Size(200, 30);
            txtOwnerEmail.TabIndex = 10;

            // lblOwnerPhone
            lblOwnerPhone.AutoSize = true;
            lblOwnerPhone.Font = new Font("Segoe UI", 10F);
            lblOwnerPhone.Location = new Point(20, 140);
            lblOwnerPhone.Name = "lblOwnerPhone";
            lblOwnerPhone.Size = new Size(110, 23);
            lblOwnerPhone.Text = "Owner Phone";

            // txtOwnerPhone
            txtOwnerPhone.Font = new Font("Segoe UI", 10F);
            txtOwnerPhone.Location = new Point(150, 135);
            txtOwnerPhone.Name = "txtOwnerPhone";
            txtOwnerPhone.Size = new Size(200, 30);
            txtOwnerPhone.TabIndex = 11;

            // lblCollectionDate
            lblCollectionDate.AutoSize = true;
            lblCollectionDate.Font = new Font("Segoe UI", 10F);
            lblCollectionDate.Location = new Point(420, 40);
            lblCollectionDate.Name = "lblCollectionDate";
            lblCollectionDate.Size = new Size(110, 23);
            lblCollectionDate.Text = "Collection Date";

            // dtpCollectionDate
            dtpCollectionDate.Font = new Font("Segoe UI", 10F);
            dtpCollectionDate.Location = new Point(550, 35);
            dtpCollectionDate.Name = "dtpCollectionDate";
            dtpCollectionDate.Size = new Size(140, 30);
            dtpCollectionDate.TabIndex = 12;

            // chkProofVerified
            chkProofVerified.AutoSize = true;
            chkProofVerified.Font = new Font("Segoe UI", 10F);
            chkProofVerified.Location = new Point(420, 90);
            chkProofVerified.Name = "chkProofVerified";
            chkProofVerified.Size = new Size(130, 27);
            chkProofVerified.TabIndex = 13;
            chkProofVerified.Text = "Proof Verified";

            // lblConditionNotes
            lblConditionNotes.AutoSize = true;
            lblConditionNotes.Font = new Font("Segoe UI", 10F);
            lblConditionNotes.Location = new Point(20, 190);
            lblConditionNotes.Name = "lblConditionNotes";
            lblConditionNotes.Size = new Size(130, 23);
            lblConditionNotes.Text = "Item Condition Notes";

            // txtConditionNotes
            txtConditionNotes.Font = new Font("Segoe UI", 10F);
            txtConditionNotes.Location = new Point(150, 185);
            txtConditionNotes.Multiline = true;
            txtConditionNotes.Name = "txtConditionNotes";
            txtConditionNotes.Size = new Size(540, 25);
            txtConditionNotes.TabIndex = 14;

            // pnlButtons
            pnlButtons.BackColor = Color.WhiteSmoke;
            pnlButtons.Controls.Add(btnAddItem);
            pnlButtons.Controls.Add(btnUpdateItem);
            pnlButtons.Controls.Add(btnDeleteItem);
            pnlButtons.Controls.Add(btnSearchItem);
            pnlButtons.Location = new Point(20, 600);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(700, 60);
            pnlButtons.TabIndex = 3;

            // btnAddItem
            btnAddItem.BackColor = Color.ForestGreen;
            btnAddItem.FlatStyle = FlatStyle.Flat;
            btnAddItem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddItem.ForeColor = Color.White;
            btnAddItem.Location = new Point(10, 10);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(130, 45);
            btnAddItem.TabIndex = 0;
            btnAddItem.Text = "Add Item";
            btnAddItem.UseVisualStyleBackColor = false;
            btnAddItem.Click += BtnAddItem_Click;

            // btnUpdateItem
            btnUpdateItem.BackColor = Color.DarkOrange;
            btnUpdateItem.FlatStyle = FlatStyle.Flat;
            btnUpdateItem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdateItem.ForeColor = Color.White;
            btnUpdateItem.Location = new Point(150, 10);
            btnUpdateItem.Name = "btnUpdateItem";
            btnUpdateItem.Size = new Size(130, 45);
            btnUpdateItem.TabIndex = 1;
            btnUpdateItem.Text = "Update Item";
            btnUpdateItem.UseVisualStyleBackColor = false;
            btnUpdateItem.Click += BtnUpdateItem_Click;

            // btnDeleteItem
            btnDeleteItem.BackColor = Color.DarkRed;
            btnDeleteItem.FlatStyle = FlatStyle.Flat;
            btnDeleteItem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDeleteItem.ForeColor = Color.White;
            btnDeleteItem.Location = new Point(290, 10);
            btnDeleteItem.Name = "btnDeleteItem";
            btnDeleteItem.Size = new Size(130, 45);
            btnDeleteItem.TabIndex = 2;
            btnDeleteItem.Text = "Delete Item";
            btnDeleteItem.UseVisualStyleBackColor = false;
            btnDeleteItem.Click += BtnDeleteItem_Click;

            // btnSearchItem
            btnSearchItem.BackColor = Color.RoyalBlue;
            btnSearchItem.FlatStyle = FlatStyle.Flat;
            btnSearchItem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSearchItem.ForeColor = Color.White;
            btnSearchItem.Location = new Point(430, 10);
            btnSearchItem.Name = "btnSearchItem";
            btnSearchItem.Size = new Size(130, 45);
            btnSearchItem.TabIndex = 3;
            btnSearchItem.Text = "Search Item";
            btnSearchItem.UseVisualStyleBackColor = false;
            btnSearchItem.Click += BtnSearchItem_Click;

            // dgvInventory
            dgvInventory.AllowUserToAddRows = false;
            dgvInventory.AllowUserToDeleteRows = false;
            dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventory.BackgroundColor = Color.White;
            dgvInventory.BorderStyle = BorderStyle.Fixed3D;
            dgvInventory.Location = new Point(20, 670);
            dgvInventory.Name = "dgvInventory";
            dgvInventory.ReadOnly = true;
            dgvInventory.RowHeadersVisible = false;
            dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventory.Size = new Size(700, 200);
            dgvInventory.TabIndex = 4;
            dgvInventory.CellClick += new DataGridViewCellEventHandler(dgvInventory_CellClick);

            // FrmManageItems
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1000, 800);
            Controls.Add(dgvInventory);
            Controls.Add(pnlButtons);
            Controls.Add(grpOwnerDetails);
            Controls.Add(grpItemDetails);
            Controls.Add(pnlHeader);
            Name = "FrmManageItems";
            Text = "Manage Items";
            WindowState = FormWindowState.Maximized;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpItemDetails.ResumeLayout(false);
            grpItemDetails.PerformLayout();
            grpOwnerDetails.ResumeLayout(false);
            grpOwnerDetails.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvInventory).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}