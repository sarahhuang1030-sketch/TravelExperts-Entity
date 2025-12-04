using Workshop03.Utils;

namespace Workshop03
{
    partial class EntityDetailForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlToolbar = new Panel();
            btnUserMenu = new Button();
            btnBack = new Button();
            pnlMainContainer = new Panel();
            pnlDetailWrapper = new Panel();
            pnlFields = new RoundedPanel();
            pnlFieldGrid = new Panel();
            txtField4Value = new TextBox();
            lblField4Label = new Label();
            txtField3Value = new TextBox();
            lblField3Label = new Label();
            txtField2Value = new TextBox();
            lblField2Label = new Label();
            txtField1Value = new TextBox();
            lblField1Label = new Label();
            lblSectionTitle = new Label();
            pnlDetailHeader = new RoundedPanel();
            btnSave = new Button();
            btnDelete = new Button();
            lblDetailMeta = new Label();
            pnlMasterWrapper = new RoundedPanel();
            lstMaster = new ListBox();
            pnlMasterHeader = new Panel();
            btnAddNew = new Button();
            txtSearch = new TextBox();
            lblMasterTitle = new Label();
            pnlToolbar.SuspendLayout();
            pnlMainContainer.SuspendLayout();
            pnlDetailWrapper.SuspendLayout();

            pnlFields.SuspendLayout();
            pnlFieldGrid.SuspendLayout();
            pnlDetailHeader.SuspendLayout();
            pnlMasterWrapper.SuspendLayout();
            pnlMasterHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(btnUserMenu);
            pnlToolbar.Controls.Add(btnBack);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 0);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1400, 70);
            pnlToolbar.TabIndex = 0;
            // 
            // btnUserMenu
            // 
            btnUserMenu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUserMenu.BackColor = Color.FromArgb(37, 99, 235);
            btnUserMenu.Cursor = Cursors.Hand;
            btnUserMenu.FlatAppearance.BorderSize = 0;
            btnUserMenu.FlatStyle = FlatStyle.Flat;
            btnUserMenu.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnUserMenu.ForeColor = Color.White;
            btnUserMenu.Location = new Point(1270, 18);
            btnUserMenu.Name = "btnUserMenu";
            btnUserMenu.Size = new Size(120, 35);
            btnUserMenu.TabIndex = 1;
            btnUserMenu.Text = "John Admin ▾";
            btnUserMenu.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.White;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            btnBack.FlatAppearance.BorderSize = 2;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(37, 99, 235);
            btnBack.Location = new Point(30, 18);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(100, 35);
            btnBack.TabIndex = 0;
            btnBack.Text = "← Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // pnlMainContainer
            // 
            pnlMainContainer.AutoScroll = true;
            pnlMainContainer.BackColor = Color.FromArgb(59, 130, 246);
            pnlMainContainer.Controls.Add(pnlDetailWrapper);
            pnlMainContainer.Controls.Add(pnlMasterWrapper);
            pnlMainContainer.Dock = DockStyle.Fill;
            pnlMainContainer.Location = new Point(0, 70);
            pnlMainContainer.Name = "pnlMainContainer";
            pnlMainContainer.Padding = new Padding(20);
            pnlMainContainer.Size = new Size(1400, 730);
            pnlMainContainer.TabIndex = 1;
            pnlMainContainer.Paint += pnlMainContainer_Paint;
            // 
            // pnlDetailWrapper
            // 
            pnlDetailWrapper.AutoScroll = true;
            pnlDetailWrapper.BackColor = Color.Transparent;
            pnlDetailWrapper.Controls.Add(pnlFields);
            pnlDetailWrapper.Controls.Add(pnlDetailHeader);
            pnlDetailWrapper.Location = new Point(440, 20);
            pnlDetailWrapper.Name = "pnlDetailWrapper";
            pnlDetailWrapper.Size = new Size(950, 690);
            pnlDetailWrapper.TabIndex = 1;
            // 
            // pnlFields
            // 
            pnlFields.BackColor = Color.White;
            pnlFields.Controls.Add(pnlFieldGrid);
            pnlFields.Controls.Add(lblSectionTitle);
            pnlFields.Location = new Point(0, 120);
            pnlFields.Name = "pnlFields";
            pnlFields.Padding = new Padding(25);
            pnlFields.Size = new Size(920, 600);
            pnlFields.TabIndex = 1;
            // 
            // pnlFieldGrid
            // 
            pnlFieldGrid.AutoScroll = true;
            pnlFieldGrid.BackColor = Color.White;
            pnlFieldGrid.Controls.Add(txtField4Value);
            pnlFieldGrid.Controls.Add(lblField4Label);
            pnlFieldGrid.Controls.Add(txtField3Value);
            pnlFieldGrid.Controls.Add(lblField3Label);
            pnlFieldGrid.Controls.Add(txtField2Value);
            pnlFieldGrid.Controls.Add(lblField2Label);
            pnlFieldGrid.Controls.Add(txtField1Value);
            pnlFieldGrid.Controls.Add(lblField1Label);
            pnlFieldGrid.Location = new Point(25, 60);
            pnlFieldGrid.Name = "pnlFieldGrid";
            pnlFieldGrid.Size = new Size(870, 515);
            pnlFieldGrid.TabIndex = 1;
            // 
            // txtField4Value
            // 
            txtField4Value.BackColor = Color.White;
            txtField4Value.BorderStyle = BorderStyle.FixedSingle;
            txtField4Value.Font = new Font("Segoe UI", 10F);
            txtField4Value.ForeColor = Color.FromArgb(30, 41, 59);
            txtField4Value.Location = new Point(425, 100);
            txtField4Value.Name = "txtField4Value";
            txtField4Value.Size = new Size(400, 25);
            txtField4Value.TabIndex = 7;
            txtField4Value.Text = "$2,499.00";
            // 
            // lblField4Label
            // 
            lblField4Label.AutoSize = true;
            lblField4Label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblField4Label.ForeColor = Color.FromArgb(100, 116, 139);
            lblField4Label.Location = new Point(425, 75);
            lblField4Label.Name = "lblField4Label";
            lblField4Label.Size = new Size(71, 15);
            lblField4Label.TabIndex = 6;
            lblField4Label.Text = "BASE PRICE";
            // 
            // txtField3Value
            // 
            txtField3Value.BackColor = Color.White;
            txtField3Value.BorderStyle = BorderStyle.FixedSingle;
            txtField3Value.Font = new Font("Segoe UI", 10F);
            txtField3Value.ForeColor = Color.FromArgb(30, 41, 59);
            txtField3Value.Location = new Point(0, 100);
            txtField3Value.Name = "txtField3Value";
            txtField3Value.Size = new Size(400, 25);
            txtField3Value.TabIndex = 5;
            txtField3Value.Text = "2025-01-15";
            // 
            // lblField3Label
            // 
            lblField3Label.AutoSize = true;
            lblField3Label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblField3Label.ForeColor = Color.FromArgb(100, 116, 139);
            lblField3Label.Location = new Point(0, 75);
            lblField3Label.Name = "lblField3Label";
            lblField3Label.Size = new Size(63, 15);
            lblField3Label.TabIndex = 4;
            lblField3Label.Text = "END DATE";
            // 
            // txtField2Value
            // 
            txtField2Value.BackColor = Color.White;
            txtField2Value.BorderStyle = BorderStyle.FixedSingle;
            txtField2Value.Font = new Font("Segoe UI", 10F);
            txtField2Value.ForeColor = Color.FromArgb(30, 41, 59);
            txtField2Value.Location = new Point(425, 25);
            txtField2Value.Name = "txtField2Value";
            txtField2Value.Size = new Size(400, 25);
            txtField2Value.TabIndex = 3;
            txtField2Value.Text = "2025-01-01";
            // 
            // lblField2Label
            // 
            lblField2Label.AutoSize = true;
            lblField2Label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblField2Label.ForeColor = Color.FromArgb(100, 116, 139);
            lblField2Label.Location = new Point(425, 0);
            lblField2Label.Name = "lblField2Label";
            lblField2Label.Size = new Size(75, 15);
            lblField2Label.TabIndex = 2;
            lblField2Label.Text = "START DATE";
            // 
            // txtField1Value
            // 
            txtField1Value.BackColor = Color.White;
            txtField1Value.BorderStyle = BorderStyle.FixedSingle;
            txtField1Value.Font = new Font("Segoe UI", 10F);
            txtField1Value.ForeColor = Color.FromArgb(30, 41, 59);
            txtField1Value.Location = new Point(0, 25);
            txtField1Value.Name = "txtField1Value";
            txtField1Value.Size = new Size(400, 25);
            txtField1Value.TabIndex = 1;
            txtField1Value.Text = "Caribbean New Year";
            // 
            // lblField1Label
            // 
            lblField1Label.AutoSize = true;
            lblField1Label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblField1Label.ForeColor = Color.FromArgb(100, 116, 139);
            lblField1Label.Location = new Point(0, 0);
            lblField1Label.Name = "lblField1Label";
            lblField1Label.Size = new Size(96, 15);
            lblField1Label.TabIndex = 0;
            lblField1Label.Text = "PACKAGE NAME";
            // 
            // lblSectionTitle
            // 
            lblSectionTitle.AutoSize = true;
            lblSectionTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSectionTitle.ForeColor = Color.FromArgb(30, 64, 175);
            lblSectionTitle.Location = new Point(25, 25);
            lblSectionTitle.Name = "lblSectionTitle";
            lblSectionTitle.Size = new Size(170, 21);
            lblSectionTitle.TabIndex = 0;
            lblSectionTitle.Text = "Package Information";
            // 
            // pnlDetailHeader
            // 
            pnlDetailHeader.BackColor = Color.White;
            pnlDetailHeader.Controls.Add(btnSave);
            pnlDetailHeader.Controls.Add(btnDelete);
            pnlDetailHeader.Controls.Add(lblDetailMeta);
            pnlDetailHeader.Location = new Point(0, 0);
            pnlDetailHeader.Name = "pnlDetailHeader";
            pnlDetailHeader.Padding = new Padding(25);
            pnlDetailHeader.Size = new Size(920, 100);
            pnlDetailHeader.TabIndex = 0;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(5, 150, 105);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(780, 32);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(130, 38);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save Changes";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(670, 32);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 38);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // lblDetailMeta
            // 
            lblDetailMeta.AutoSize = true;
            lblDetailMeta.Font = new Font("Segoe UI", 9F);
            lblDetailMeta.ForeColor = Color.FromArgb(100, 116, 139);
            lblDetailMeta.Location = new Point(25, 58);
            lblDetailMeta.Name = "lblDetailMeta";
            lblDetailMeta.Size = new Size(152, 15);
            lblDetailMeta.TabIndex = 0;
            lblDetailMeta.Text = "Last modified: Nov 20, 2024";
            // 
            // pnlMasterWrapper
            // 
            pnlMasterWrapper.BackColor = Color.White;
            pnlMasterWrapper.Controls.Add(lstMaster);
            pnlMasterWrapper.Controls.Add(pnlMasterHeader);
            pnlMasterWrapper.Location = new Point(20, 20);
            pnlMasterWrapper.Name = "pnlMasterWrapper";
            pnlMasterWrapper.Size = new Size(400, 690);
            pnlMasterWrapper.TabIndex = 0;
            // 
            // lstMaster
            // 
            lstMaster.BorderStyle = BorderStyle.None;
            lstMaster.Dock = DockStyle.Fill;
            lstMaster.DrawMode = DrawMode.OwnerDrawFixed;
            lstMaster.Font = new Font("Segoe UI", 9.75F);
            lstMaster.ForeColor = Color.FromArgb(30, 41, 59);
            lstMaster.FormattingEnabled = true;
            lstMaster.ItemHeight = 60;
            lstMaster.Location = new Point(0, 150);
            lstMaster.Name = "lstMaster";
            lstMaster.Size = new Size(400, 540);
            lstMaster.TabIndex = 1;
            lstMaster.DrawItem += lstMaster_DrawItem;
            // 
            // pnlMasterHeader
            // 
            pnlMasterHeader.BackColor = Color.White;
            pnlMasterHeader.Controls.Add(btnAddNew);
            pnlMasterHeader.Controls.Add(txtSearch);
            pnlMasterHeader.Controls.Add(lblMasterTitle);
            pnlMasterHeader.Dock = DockStyle.Top;
            pnlMasterHeader.Location = new Point(0, 0);
            pnlMasterHeader.Name = "pnlMasterHeader";
            pnlMasterHeader.Padding = new Padding(20);
            pnlMasterHeader.Size = new Size(400, 150);
            pnlMasterHeader.TabIndex = 0;
            // 
            // btnAddNew
            // 
            btnAddNew.BackColor = Color.FromArgb(37, 99, 235);
            btnAddNew.Cursor = Cursors.Hand;
            btnAddNew.FlatAppearance.BorderSize = 0;
            btnAddNew.FlatStyle = FlatStyle.Flat;
            btnAddNew.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnAddNew.ForeColor = Color.White;
            btnAddNew.Location = new Point(20, 100);
            btnAddNew.Name = "btnAddNew";
            btnAddNew.Size = new Size(360, 40);
            btnAddNew.TabIndex = 2;
            btnAddNew.Text = "+ Add New";
            btnAddNew.UseVisualStyleBackColor = false;
            btnAddNew.Click += btnAddNew_Click;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(248, 250, 252);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.ForeColor = Color.FromArgb(100, 116, 139);
            txtSearch.Location = new Point(20, 60);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(360, 25);
            txtSearch.TabIndex = 1;
            txtSearch.Text = "Search...";
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblMasterTitle
            // 
            lblMasterTitle.AutoSize = true;
            lblMasterTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            lblMasterTitle.ForeColor = Color.FromArgb(30, 64, 175);
            lblMasterTitle.Location = new Point(20, 20);
            lblMasterTitle.Name = "lblMasterTitle";
            lblMasterTitle.Size = new Size(122, 25);
            lblMasterTitle.TabIndex = 0;
            lblMasterTitle.Text = "All Packages";
            // 
            // EntityDetailForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(59, 130, 246);
            ClientSize = new Size(1400, 800);
            Controls.Add(pnlMainContainer);
            Controls.Add(pnlToolbar);
            MaximizeBox = false;
            MinimumSize = new Size(1400, 800);
            Name = "EntityDetailForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Travel Experts - Packages";
            pnlToolbar.ResumeLayout(false);
            pnlMainContainer.ResumeLayout(false);
            pnlDetailWrapper.ResumeLayout(false);
            pnlFields.ResumeLayout(false);
            pnlFields.PerformLayout();
            pnlFieldGrid.ResumeLayout(false);
            pnlFieldGrid.PerformLayout();
            pnlDetailHeader.ResumeLayout(false);
            pnlDetailHeader.PerformLayout();
            pnlMasterWrapper.ResumeLayout(false);
            pnlMasterHeader.ResumeLayout(false);
            pnlMasterHeader.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlToolbar;
        private Button btnBack;
        private Button btnUserMenu;
        private Panel pnlMainContainer;
        private RoundedPanel pnlMasterWrapper;
        private Panel pnlMasterHeader;
        private TextBox txtSearch;
        private Label lblMasterTitle;
        private ListBox lstMaster;
        private Button btnAddNew;
        private Panel pnlDetailWrapper;
        private RoundedPanel pnlDetailHeader;
        private Button btnDelete;
        private Label lblDetailMeta;
        private Button btnSave;
        private RoundedPanel pnlFields;
        private Panel pnlFieldGrid;
        private Label lblField2Label;
        private Label lblField1Label;
        private Label lblSectionTitle;
        private TextBox txtField2Value;
        private TextBox txtField1Value;
        private TextBox txtField4Value;
        private Label lblField4Label;
        private TextBox txtField3Value;
        private Label lblField3Label;

    }
}