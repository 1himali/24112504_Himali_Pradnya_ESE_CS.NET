namespace _24112504_Himali_Pradnya_ESE_CS.NET.Forms
{
    partial class FrmClaimItem
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblClaimTitle;
        private GroupBox grpClaimDetails;
        private Label lblSearchItem;
        private TextBox txtSearchItem;
        private Button btnSearchClaim;
        private Label lblClaimedBy;
        private TextBox txtClaimedBy;
        private Label lblClaimEmail;
        private TextBox txtClaimEmail;
        private Label lblClaimPhone;
        private TextBox txtClaimPhone;
        private Label lblClaimDate;
        private DateTimePicker dtpClaimDate;
        private CheckBox chkVerificationCompleted;
        private Button btnConfirmClaim;
        private Button btnSendAcknowledgement;
        private DataGridView dgvClaimItems;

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
            lblClaimTitle = new Label();
            grpClaimDetails = new GroupBox();
            lblSearchItem = new Label();
            txtSearchItem = new TextBox();
            btnSearchClaim = new Button();
            lblClaimedBy = new Label();
            txtClaimedBy = new TextBox();
            lblClaimEmail = new Label();
            txtClaimEmail = new TextBox();
            lblClaimPhone = new Label();
            txtClaimPhone = new TextBox();
            lblClaimDate = new Label();
            dtpClaimDate = new DateTimePicker();
            chkVerificationCompleted = new CheckBox();
            btnConfirmClaim = new Button();
            btnSendAcknowledgement = new Button();
            dgvClaimItems = new DataGridView();

            pnlHeader.SuspendLayout();
            grpClaimDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClaimItems).BeginInit();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.Navy;
            pnlHeader.Controls.Add(lblClaimTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 70;
            pnlHeader.Name = "pnlHeader";

            // lblClaimTitle
            lblClaimTitle.AutoSize = true;
            lblClaimTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblClaimTitle.ForeColor = Color.White;
            lblClaimTitle.Location = new Point(20, 15);
            lblClaimTitle.Name = "lblClaimTitle";
            lblClaimTitle.Size = new Size(200, 37);
            lblClaimTitle.Text = "Claim Item";

            // grpClaimDetails
            grpClaimDetails.Controls.Add(lblSearchItem);
            grpClaimDetails.Controls.Add(txtSearchItem);
            grpClaimDetails.Controls.Add(btnSearchClaim);
            grpClaimDetails.Controls.Add(lblClaimedBy);
            grpClaimDetails.Controls.Add(txtClaimedBy);
            grpClaimDetails.Controls.Add(lblClaimEmail);
            grpClaimDetails.Controls.Add(txtClaimEmail);
            grpClaimDetails.Controls.Add(lblClaimPhone);
            grpClaimDetails.Controls.Add(txtClaimPhone);
            grpClaimDetails.Controls.Add(lblClaimDate);
            grpClaimDetails.Controls.Add(dtpClaimDate);
            grpClaimDetails.Controls.Add(chkVerificationCompleted);
            grpClaimDetails.Controls.Add(btnConfirmClaim);
            grpClaimDetails.Controls.Add(btnSendAcknowledgement);
            grpClaimDetails.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpClaimDetails.Location = new Point(20, 80);
            grpClaimDetails.Name = "grpClaimDetails";
            grpClaimDetails.Size = new Size(700, 320);
            grpClaimDetails.TabIndex = 1;
            grpClaimDetails.TabStop = false;
            grpClaimDetails.Text = "Claim Details";

            // lblSearchItem
            lblSearchItem.AutoSize = true;
            lblSearchItem.Font = new Font("Segoe UI", 10F);
            lblSearchItem.Location = new Point(20, 40);
            lblSearchItem.Name = "lblSearchItem";
            lblSearchItem.Size = new Size(100, 23);
            lblSearchItem.Text = "Search Item";

            // txtSearchItem
            txtSearchItem.Font = new Font("Segoe UI", 10F);
            txtSearchItem.Location = new Point(150, 35);
            txtSearchItem.Name = "txtSearchItem";
            txtSearchItem.Size = new Size(250, 30);
            txtSearchItem.TabIndex = 0;

            // btnSearchClaim
            btnSearchClaim.BackColor = Color.RoyalBlue;
            btnSearchClaim.FlatStyle = FlatStyle.Flat;
            btnSearchClaim.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSearchClaim.ForeColor = Color.White;
            btnSearchClaim.Location = new Point(420, 35);
            btnSearchClaim.Name = "btnSearchClaim";
            btnSearchClaim.Size = new Size(120, 35);
            btnSearchClaim.TabIndex = 1;
            btnSearchClaim.Text = "Search";
            btnSearchClaim.UseVisualStyleBackColor = false;
            btnSearchClaim.Click += BtnSearchClaim_Click;

            // lblClaimedBy
            lblClaimedBy.AutoSize = true;
            lblClaimedBy.Font = new Font("Segoe UI", 10F);
            lblClaimedBy.Location = new Point(20, 95);
            lblClaimedBy.Name = "lblClaimedBy";
            lblClaimedBy.Size = new Size(100, 23);
            lblClaimedBy.Text = "Claimed By";

            // txtClaimedBy
            txtClaimedBy.Font = new Font("Segoe UI", 10F);
            txtClaimedBy.Location = new Point(150, 90);
            txtClaimedBy.Name = "txtClaimedBy";
            txtClaimedBy.Size = new Size(250, 30);
            txtClaimedBy.TabIndex = 2;

            // lblClaimEmail
            lblClaimEmail.AutoSize = true;
            lblClaimEmail.Font = new Font("Segoe UI", 10F);
            lblClaimEmail.Location = new Point(20, 145);
            lblClaimEmail.Name = "lblClaimEmail";
            lblClaimEmail.Size = new Size(100, 23);
            lblClaimEmail.Text = "Email";

            // txtClaimEmail
            txtClaimEmail.Font = new Font("Segoe UI", 10F);
            txtClaimEmail.Location = new Point(150, 140);
            txtClaimEmail.Name = "txtClaimEmail";
            txtClaimEmail.Size = new Size(250, 30);
            txtClaimEmail.TabIndex = 3;

            // lblClaimPhone
            lblClaimPhone.AutoSize = true;
            lblClaimPhone.Font = new Font("Segoe UI", 10F);
            lblClaimPhone.Location = new Point(20, 195);
            lblClaimPhone.Name = "lblClaimPhone";
            lblClaimPhone.Size = new Size(70, 23);
            lblClaimPhone.Text = "Phone";

            // txtClaimPhone
            txtClaimPhone.Font = new Font("Segoe UI", 10F);
            txtClaimPhone.Location = new Point(150, 190);
            txtClaimPhone.Name = "txtClaimPhone";
            txtClaimPhone.Size = new Size(250, 30);
            txtClaimPhone.TabIndex = 4;

            // lblClaimDate
            lblClaimDate.AutoSize = true;
            lblClaimDate.Font = new Font("Segoe UI", 10F);
            lblClaimDate.Location = new Point(420, 95);
            lblClaimDate.Name = "lblClaimDate";
            lblClaimDate.Size = new Size(100, 23);
            lblClaimDate.Text = "Claim Date";

            // dtpClaimDate
            dtpClaimDate.Font = new Font("Segoe UI", 10F);
            dtpClaimDate.Location = new Point(420, 120);
            dtpClaimDate.Name = "dtpClaimDate";
            dtpClaimDate.Size = new Size(250, 30);
            dtpClaimDate.TabIndex = 5;

            // chkVerificationCompleted
            chkVerificationCompleted.AutoSize = true;
            chkVerificationCompleted.Font = new Font("Segoe UI", 10F);
            chkVerificationCompleted.Location = new Point(420, 170);
            chkVerificationCompleted.Name = "chkVerificationCompleted";
            chkVerificationCompleted.Size = new Size(200, 27);
            chkVerificationCompleted.TabIndex = 6;
            chkVerificationCompleted.Text = "Verification Completed";

            // btnConfirmClaim
            btnConfirmClaim.BackColor = Color.ForestGreen;
            btnConfirmClaim.FlatStyle = FlatStyle.Flat;
            btnConfirmClaim.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConfirmClaim.ForeColor = Color.White;
            btnConfirmClaim.Location = new Point(20, 250);
            btnConfirmClaim.Name = "btnConfirmClaim";
            btnConfirmClaim.Size = new Size(150, 45);
            btnConfirmClaim.TabIndex = 7;
            btnConfirmClaim.Text = "Confirm Claim";
            btnConfirmClaim.UseVisualStyleBackColor = false;
            btnConfirmClaim.Click += BtnConfirmClaim_Click;

            // btnSendAcknowledgement
            btnSendAcknowledgement.BackColor = Color.DarkOrange;
            btnSendAcknowledgement.FlatStyle = FlatStyle.Flat;
            btnSendAcknowledgement.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSendAcknowledgement.ForeColor = Color.White;
            btnSendAcknowledgement.Location = new Point(200, 250);
            btnSendAcknowledgement.Name = "btnSendAcknowledgement";
            btnSendAcknowledgement.Size = new Size(200, 45);
            btnSendAcknowledgement.TabIndex = 8;
            btnSendAcknowledgement.Text = "Send Acknowledgement";
            btnSendAcknowledgement.UseVisualStyleBackColor = false;
            btnSendAcknowledgement.Click += BtnSendAcknowledgement_Click;

            // dgvClaimItems
            dgvClaimItems.AllowUserToAddRows = false;
            dgvClaimItems.AllowUserToDeleteRows = false;
            dgvClaimItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClaimItems.BackgroundColor = Color.White;
            dgvClaimItems.BorderStyle = BorderStyle.Fixed3D;
            dgvClaimItems.Location = new Point(20, 420);
            dgvClaimItems.Name = "dgvClaimItems";
            dgvClaimItems.ReadOnly = true;
            dgvClaimItems.RowHeadersVisible = false;
            dgvClaimItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClaimItems.Size = new Size(700, 200);
            dgvClaimItems.TabIndex = 2;
            dgvClaimItems.CellClick += new DataGridViewCellEventHandler(dgvClaimItems_CellClick);

            // FrmClaimItem
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1000, 800);
            Controls.Add(dgvClaimItems);
            Controls.Add(grpClaimDetails);
            Controls.Add(pnlHeader);
            Name = "FrmClaimItem";
            Text = "Claim Item";
            WindowState = FormWindowState.Maximized;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpClaimDetails.ResumeLayout(false);
            grpClaimDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClaimItems).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}