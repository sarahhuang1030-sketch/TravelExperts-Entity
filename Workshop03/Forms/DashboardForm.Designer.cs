namespace Travel_Experts_App
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            pnlHeader = new RoundedPanel();
            btnUserMenu = new Button();
            lblWelcome = new Label();
            lblAppTitle = new Label();
            pnlContent = new Panel();
            pnlCards = new Panel();
            cardProductSuppliers = new RoundedPanel();
            lblProductSuppliersCount = new Label();
            lblProductSuppliersDesc = new Label();
            lblProductSuppliersTitle = new Label();
            cardSuppliers = new RoundedPanel();
            lblSuppliersCount = new Label();
            lblSuppliersDesc = new Label();
            lblSuppliersTitle = new Label();
            cardProducts = new RoundedPanel();
            lblProductsCount = new Label();
            lblProductsDesc = new Label();
            lblProductsTitle = new Label();
            cardAgencies = new RoundedPanel();
            lblAgenciesCount = new Label();
            lblAgenciesDesc = new Label();
            lblAgenciesTitle = new Label();
            cardAgents = new RoundedPanel();
            lblAgentsCount = new Label();
            lblAgentsDesc = new Label();
            lblAgentsTitle = new Label();
            cardPackages = new RoundedPanel();
            lblPackagesCount = new Label();
            lblPackagesDesc = new Label();
            lblPackagesTitle = new Label();
            lblSubtitle = new Label();
            pnlHeader.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlCards.SuspendLayout();
            cardProductSuppliers.SuspendLayout();
            cardSuppliers.SuspendLayout();
            cardProducts.SuspendLayout();
            cardAgencies.SuspendLayout();
            cardAgents.SuspendLayout();
            cardPackages.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.AutoSize = true;
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnUserMenu);
            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.Controls.Add(lblAppTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(40, 40, 40, 20);
            pnlHeader.MinimumSize = new Size(0, 100);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(40, 20, 40, 20);
            pnlHeader.Size = new Size(1364, 100);
            pnlHeader.TabIndex = 0;
            // 
            // btnUserMenu
            // 
            btnUserMenu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUserMenu.BackColor = Color.FromArgb(59, 130, 246);
            btnUserMenu.Cursor = Cursors.Hand;
            btnUserMenu.FlatAppearance.BorderSize = 0;
            btnUserMenu.FlatStyle = FlatStyle.Flat;
            btnUserMenu.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUserMenu.ForeColor = Color.White;
            btnUserMenu.Location = new Point(1220, 32);
            btnUserMenu.Name = "btnUserMenu";
            btnUserMenu.Size = new Size(120, 40);
            btnUserMenu.TabIndex = 2;
            btnUserMenu.Text = "John Admin ▾";
            btnUserMenu.UseVisualStyleBackColor = false;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(100, 116, 139);
            lblWelcome.Location = new Point(40, 57);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(272, 19);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Welcome back! What would you like to do?";
            // 
            // lblAppTitle
            // 
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppTitle.ForeColor = Color.FromArgb(30, 64, 175);
            lblAppTitle.Location = new Point(40, 20);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(174, 32);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "Travel Experts";
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(59, 130, 246);
            pnlContent.Controls.Add(pnlCards);
            pnlContent.Controls.Add(lblSubtitle);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 100);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(40);
            pnlContent.Size = new Size(1364, 761);
            pnlContent.TabIndex = 3;
            pnlContent.Paint += pnlContent_Paint;
            // 
            // pnlCards
            // 
            pnlCards.BackColor = Color.Transparent;
            pnlCards.Controls.Add(cardProductSuppliers);
            pnlCards.Controls.Add(cardSuppliers);
            pnlCards.Controls.Add(cardProducts);
            pnlCards.Controls.Add(cardAgencies);
            pnlCards.Controls.Add(cardAgents);
            pnlCards.Controls.Add(cardPackages);
            pnlCards.Location = new Point(40, 90);
            pnlCards.Name = "pnlCards";
            pnlCards.Size = new Size(1320, 620);
            pnlCards.TabIndex = 1;
            // 
            // cardProductSuppliers
            // 
            cardProductSuppliers.BackColor = Color.White;
            cardProductSuppliers.Controls.Add(lblProductSuppliersCount);
            cardProductSuppliers.Controls.Add(lblProductSuppliersDesc);
            cardProductSuppliers.Controls.Add(lblProductSuppliersTitle);
            cardProductSuppliers.Cursor = Cursors.Hand;
            cardProductSuppliers.Location = new Point(880, 320);
            cardProductSuppliers.Name = "cardProductSuppliers";
            cardProductSuppliers.Padding = new Padding(30);
            cardProductSuppliers.Size = new Size(400, 280);
            cardProductSuppliers.TabIndex = 5;
            cardProductSuppliers.Click += cardProductSuppliers_Click;
            // 
            // lblProductSuppliersCount
            // 
            lblProductSuppliersCount.AutoSize = true;
            lblProductSuppliersCount.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProductSuppliersCount.ForeColor = Color.FromArgb(59, 130, 246);
            lblProductSuppliersCount.Location = new Point(30, 230);
            lblProductSuppliersCount.Name = "lblProductSuppliersCount";
            lblProductSuppliersCount.Size = new Size(77, 21);
            lblProductSuppliersCount.TabIndex = 2;
            lblProductSuppliersCount.Text = "289 links";
            lblProductSuppliersCount.Click += cardProductSuppliers_Click;
            // 
            // lblProductSuppliersDesc
            // 
            lblProductSuppliersDesc.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProductSuppliersDesc.ForeColor = Color.FromArgb(100, 116, 139);
            lblProductSuppliersDesc.Location = new Point(30, 70);
            lblProductSuppliersDesc.Name = "lblProductSuppliersDesc";
            lblProductSuppliersDesc.Size = new Size(340, 60);
            lblProductSuppliersDesc.TabIndex = 1;
            lblProductSuppliersDesc.Text = "Link products with their suppliers";
            lblProductSuppliersDesc.Click += cardProductSuppliers_Click;
            // 
            // lblProductSuppliersTitle
            // 
            lblProductSuppliersTitle.AutoSize = true;
            lblProductSuppliersTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProductSuppliersTitle.ForeColor = Color.FromArgb(30, 64, 175);
            lblProductSuppliersTitle.Location = new Point(30, 30);
            lblProductSuppliersTitle.Name = "lblProductSuppliersTitle";
            lblProductSuppliersTitle.Size = new Size(225, 30);
            lblProductSuppliersTitle.TabIndex = 0;
            lblProductSuppliersTitle.Text = "🔗 Product-Suppliers";
            lblProductSuppliersTitle.Click += cardProductSuppliers_Click;
            // 
            // cardSuppliers
            // 
            cardSuppliers.BackColor = Color.White;
            cardSuppliers.Controls.Add(lblSuppliersCount);
            cardSuppliers.Controls.Add(lblSuppliersDesc);
            cardSuppliers.Controls.Add(lblSuppliersTitle);
            cardSuppliers.Cursor = Cursors.Hand;
            cardSuppliers.Location = new Point(440, 320);
            cardSuppliers.Name = "cardSuppliers";
            cardSuppliers.Padding = new Padding(30);
            cardSuppliers.Size = new Size(400, 280);
            cardSuppliers.TabIndex = 4;
            cardSuppliers.Click += cardSuppliers_Click;
            // 
            // lblSuppliersCount
            // 
            lblSuppliersCount.AutoSize = true;
            lblSuppliersCount.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSuppliersCount.ForeColor = Color.FromArgb(59, 130, 246);
            lblSuppliersCount.Location = new Point(30, 230);
            lblSuppliersCount.Name = "lblSuppliersCount";
            lblSuppliersCount.Size = new Size(101, 21);
            lblSuppliersCount.TabIndex = 2;
            lblSuppliersCount.Text = "43 suppliers";
            lblSuppliersCount.Click += cardSuppliers_Click;
            // 
            // lblSuppliersDesc
            // 
            lblSuppliersDesc.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSuppliersDesc.ForeColor = Color.FromArgb(100, 116, 139);
            lblSuppliersDesc.Location = new Point(30, 70);
            lblSuppliersDesc.Name = "lblSuppliersDesc";
            lblSuppliersDesc.Size = new Size(340, 60);
            lblSuppliersDesc.TabIndex = 1;
            lblSuppliersDesc.Text = "Manage supplier partnerships and contacts";
            lblSuppliersDesc.Click += cardSuppliers_Click;
            // 
            // lblSuppliersTitle
            // 
            lblSuppliersTitle.AutoSize = true;
            lblSuppliersTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSuppliersTitle.ForeColor = Color.FromArgb(30, 64, 175);
            lblSuppliersTitle.Location = new Point(30, 30);
            lblSuppliersTitle.Name = "lblSuppliersTitle";
            lblSuppliersTitle.Size = new Size(140, 30);
            lblSuppliersTitle.TabIndex = 0;
            lblSuppliersTitle.Text = "🚚 Suppliers";
            lblSuppliersTitle.Click += cardSuppliers_Click;
            // 
            // cardProducts
            // 
            cardProducts.BackColor = Color.White;
            cardProducts.Controls.Add(lblProductsCount);
            cardProducts.Controls.Add(lblProductsDesc);
            cardProducts.Controls.Add(lblProductsTitle);
            cardProducts.Cursor = Cursors.Hand;
            cardProducts.Location = new Point(0, 320);
            cardProducts.Name = "cardProducts";
            cardProducts.Padding = new Padding(30);
            cardProducts.Size = new Size(400, 280);
            cardProducts.TabIndex = 3;
            cardProducts.Click += cardProducts_Click;
            // 
            // lblProductsCount
            // 
            lblProductsCount.AutoSize = true;
            lblProductsCount.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProductsCount.ForeColor = Color.FromArgb(59, 130, 246);
            lblProductsCount.Location = new Point(30, 230);
            lblProductsCount.Name = "lblProductsCount";
            lblProductsCount.Size = new Size(108, 21);
            lblProductsCount.TabIndex = 2;
            lblProductsCount.Text = "156 products";
            lblProductsCount.Click += cardProducts_Click;
            // 
            // lblProductsDesc
            // 
            lblProductsDesc.Font = new Font("Segoe UI", 9.75F);
            lblProductsDesc.ForeColor = Color.FromArgb(100, 116, 139);
            lblProductsDesc.Location = new Point(30, 70);
            lblProductsDesc.Name = "lblProductsDesc";
            lblProductsDesc.Size = new Size(340, 60);
            lblProductsDesc.TabIndex = 1;
            lblProductsDesc.Text = "Manage travel products and services offered";
            lblProductsDesc.Click += cardProducts_Click;
            // 
            // lblProductsTitle
            // 
            lblProductsTitle.AutoSize = true;
            lblProductsTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProductsTitle.ForeColor = Color.FromArgb(30, 64, 175);
            lblProductsTitle.Location = new Point(30, 30);
            lblProductsTitle.Name = "lblProductsTitle";
            lblProductsTitle.Size = new Size(136, 30);
            lblProductsTitle.TabIndex = 0;
            lblProductsTitle.Text = "🎫 Products";
            lblProductsTitle.Click += cardProducts_Click;
            // 
            // cardAgencies
            // 
            cardAgencies.BackColor = Color.White;
            cardAgencies.Controls.Add(lblAgenciesCount);
            cardAgencies.Controls.Add(lblAgenciesDesc);
            cardAgencies.Controls.Add(lblAgenciesTitle);
            cardAgencies.Cursor = Cursors.Hand;
            cardAgencies.Location = new Point(880, 0);
            cardAgencies.Name = "cardAgencies";
            cardAgencies.Padding = new Padding(30);
            cardAgencies.Size = new Size(400, 280);
            cardAgencies.TabIndex = 2;
            cardAgencies.Click += cardAgencies_Click;
            // 
            // lblAgenciesCount
            // 
            lblAgenciesCount.AutoSize = true;
            lblAgenciesCount.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgenciesCount.ForeColor = Color.FromArgb(59, 130, 246);
            lblAgenciesCount.Location = new Point(30, 230);
            lblAgenciesCount.Name = "lblAgenciesCount";
            lblAgenciesCount.Size = new Size(90, 21);
            lblAgenciesCount.TabIndex = 2;
            lblAgenciesCount.Text = "5 agencies";
            lblAgenciesCount.Click += cardAgencies_Click;
            // 
            // lblAgenciesDesc
            // 
            lblAgenciesDesc.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAgenciesDesc.ForeColor = Color.FromArgb(100, 116, 139);
            lblAgenciesDesc.Location = new Point(30, 70);
            lblAgenciesDesc.Name = "lblAgenciesDesc";
            lblAgenciesDesc.Size = new Size(340, 60);
            lblAgenciesDesc.TabIndex = 1;
            lblAgenciesDesc.Text = "Manage agency locations and contact details";
            lblAgenciesDesc.Click += cardAgencies_Click;
            // 
            // lblAgenciesTitle
            // 
            lblAgenciesTitle.AutoSize = true;
            lblAgenciesTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgenciesTitle.ForeColor = Color.FromArgb(30, 64, 175);
            lblAgenciesTitle.Location = new Point(30, 30);
            lblAgenciesTitle.Name = "lblAgenciesTitle";
            lblAgenciesTitle.Size = new Size(137, 30);
            lblAgenciesTitle.TabIndex = 0;
            lblAgenciesTitle.Text = "🏢 Agencies";
            lblAgenciesTitle.Click += cardAgencies_Click;
            // 
            // cardAgents
            // 
            cardAgents.BackColor = Color.White;
            cardAgents.Controls.Add(lblAgentsCount);
            cardAgents.Controls.Add(lblAgentsDesc);
            cardAgents.Controls.Add(lblAgentsTitle);
            cardAgents.Cursor = Cursors.Hand;
            cardAgents.Location = new Point(440, 0);
            cardAgents.Name = "cardAgents";
            cardAgents.Padding = new Padding(30);
            cardAgents.Size = new Size(400, 280);
            cardAgents.TabIndex = 1;
            cardAgents.Click += cardAgents_Click;
            // 
            // lblAgentsCount
            // 
            lblAgentsCount.AutoSize = true;
            lblAgentsCount.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgentsCount.ForeColor = Color.FromArgb(59, 130, 246);
            lblAgentsCount.Location = new Point(30, 230);
            lblAgentsCount.Name = "lblAgentsCount";
            lblAgentsCount.Size = new Size(83, 21);
            lblAgentsCount.TabIndex = 2;
            lblAgentsCount.Text = "12 agents";
            lblAgentsCount.Click += cardAgents_Click;
            // 
            // lblAgentsDesc
            // 
            lblAgentsDesc.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAgentsDesc.ForeColor = Color.FromArgb(100, 116, 139);
            lblAgentsDesc.Location = new Point(30, 70);
            lblAgentsDesc.Name = "lblAgentsDesc";
            lblAgentsDesc.Size = new Size(340, 60);
            lblAgentsDesc.TabIndex = 1;
            lblAgentsDesc.Text = "Manage travel agents and their information";
            lblAgentsDesc.Click += cardAgents_Click;
            // 
            // lblAgentsTitle
            // 
            lblAgentsTitle.AutoSize = true;
            lblAgentsTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgentsTitle.ForeColor = Color.FromArgb(30, 64, 175);
            lblAgentsTitle.Location = new Point(30, 30);
            lblAgentsTitle.Name = "lblAgentsTitle";
            lblAgentsTitle.Size = new Size(118, 30);
            lblAgentsTitle.TabIndex = 0;
            lblAgentsTitle.Text = "👤 Agents";
            lblAgentsTitle.Click += cardAgents_Click;
            // 
            // cardPackages
            // 
            cardPackages.BackColor = Color.White;
            cardPackages.Controls.Add(lblPackagesCount);
            cardPackages.Controls.Add(lblPackagesDesc);
            cardPackages.Controls.Add(lblPackagesTitle);
            cardPackages.Cursor = Cursors.Hand;
            cardPackages.Location = new Point(0, 0);
            cardPackages.Name = "cardPackages";
            cardPackages.Padding = new Padding(30);
            cardPackages.Size = new Size(400, 280);
            cardPackages.TabIndex = 0;
            cardPackages.Click += cardPackages_Click;
            // 
            // lblPackagesCount
            // 
            lblPackagesCount.AutoSize = true;
            lblPackagesCount.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPackagesCount.ForeColor = Color.FromArgb(59, 130, 246);
            lblPackagesCount.Location = new Point(30, 230);
            lblPackagesCount.Name = "lblPackagesCount";
            lblPackagesCount.Size = new Size(103, 21);
            lblPackagesCount.TabIndex = 2;
            lblPackagesCount.Text = "24 packages";
            lblPackagesCount.Click += cardPackages_Click;
            // 
            // lblPackagesDesc
            // 
            lblPackagesDesc.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPackagesDesc.ForeColor = Color.FromArgb(100, 116, 139);
            lblPackagesDesc.Location = new Point(30, 70);
            lblPackagesDesc.Name = "lblPackagesDesc";
            lblPackagesDesc.Size = new Size(340, 60);
            lblPackagesDesc.TabIndex = 1;
            lblPackagesDesc.Text = "Manage travel packages, pricing, and availability";
            lblPackagesDesc.Click += cardPackages_Click;
            // 
            // lblPackagesTitle
            // 
            lblPackagesTitle.AutoSize = true;
            lblPackagesTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPackagesTitle.ForeColor = Color.FromArgb(30, 64, 175);
            lblPackagesTitle.Location = new Point(30, 30);
            lblPackagesTitle.Name = "lblPackagesTitle";
            lblPackagesTitle.Size = new Size(138, 30);
            lblPackagesTitle.TabIndex = 0;
            lblPackagesTitle.Text = "📦 Packages";
            lblPackagesTitle.Click += cardPackages_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.White;
            lblSubtitle.Location = new Point(40, 40);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(241, 25);
            lblSubtitle.TabIndex = 0;
            lblSubtitle.Text = "Select a module to manage";
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(59, 130, 246);
            ClientSize = new Size(1364, 861);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            MaximizeBox = false;
            MinimumSize = new Size(845, 436);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Travel Experts - Dashboard";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            pnlCards.ResumeLayout(false);
            cardProductSuppliers.ResumeLayout(false);
            cardProductSuppliers.PerformLayout();
            cardSuppliers.ResumeLayout(false);
            cardSuppliers.PerformLayout();
            cardProducts.ResumeLayout(false);
            cardProducts.PerformLayout();
            cardAgencies.ResumeLayout(false);
            cardAgencies.PerformLayout();
            cardAgents.ResumeLayout(false);
            cardAgents.PerformLayout();
            cardPackages.ResumeLayout(false);
            cardPackages.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RoundedPanel pnlHeader;
        private Label lblWelcome;
        private Label lblAppTitle;
        private Button btnUserMenu;
        private Panel pnlContent;
        private Panel pnlCards;
        private Label lblSubtitle;
        private RoundedPanel cardPackages;
        private Label lblPackagesTitle;
        private Label lblPackagesCount;
        private Label lblPackagesDesc;
        private RoundedPanel cardAgents;
        private Label lblAgentsCount;
        private Label lblAgentsDesc;
        private Label lblAgentsTitle;
        private RoundedPanel cardAgencies;
        private Label lblAgenciesTitle;
        private RoundedPanel cardProducts;
        private Label lblAgenciesCount;
        private Label lblAgenciesDesc;
        private Label lblProductsDesc;
        private Label lblProductsTitle;
        private RoundedPanel cardSuppliers;
        private Label lblSuppliersCount;
        private Label lblSuppliersDesc;
        private Label lblSuppliersTitle;
        private Label lblProductsCount;
        private RoundedPanel cardProductSuppliers;
        private Label lblProductSuppliersCount;
        private Label lblProductSuppliersDesc;
        private Label lblProductSuppliersTitle;
    }
}