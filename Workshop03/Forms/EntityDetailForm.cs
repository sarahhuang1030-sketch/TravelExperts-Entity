namespace Workshop03
{
    public partial class EntityDetailForm : Form
    {
        #region Fields

        private readonly DynamicFormBuilder formBuilder;
        private readonly string currentEntityType;
        private readonly object currentService;
        private object currentEntity;

        // Lookup dictionaries for Product-Supplier dropdowns
        private Dictionary<string, int> productLookup = [];
        private Dictionary<string, int> supplierLookup = [];
        // Lookup dictionaries for agent dropdowns
        private Dictionary<string, int> agencyLookup = [];
        // Lookup dictionary for product-supplier combinations
        private Dictionary<string, int> productSupplierLookup = [];

        private ProductSupplierService _productSupplierServicePSM = new();
        private PackageProductSupplierService _packageProductService = new();

        #endregion

        #region Constructor

        public EntityDetailForm(object service, string entityType)
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            currentEntityType = entityType;
            currentService = service;

            formBuilder = new DynamicFormBuilder(pnlFieldGrid);

            InitializeForEntity(entityType);
            LoadDataFromDatabase();
        }

        #endregion

        #region Form Lifecycle & Paint Events

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            lstMaster.SelectedIndexChanged += (s, ev) => LoadDetailForSelectedItem();
        }

        // Paint event for gradient background
        private void pnlMainContainer_Paint(object sender, PaintEventArgs e)
        {
            // Create gradient brush (light blue to medium blue, top to bottom)
            using LinearGradientBrush brush = new(
                pnlMainContainer.ClientRectangle,
                Color.FromArgb(96, 165, 250),   // Light blue #60a5fa
                Color.FromArgb(59, 130, 246),   // Medium blue #3b82f6
                LinearGradientMode.Vertical);
            e.Graphics.FillRectangle(brush, pnlMainContainer.ClientRectangle);
        }

        // Custom draw list items
        private void lstMaster_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();

            // Determine colors based on selection
            Color backgroundColor;
            Color textColor;
            Color subTextColor;

            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                // Selected item colors
                backgroundColor = Color.FromArgb(37, 99, 235); // Blue #2563eb
                textColor = Color.White;
                subTextColor = Color.FromArgb(191, 219, 254); // Light blue
            }
            else
            {
                // Normal item colors
                backgroundColor = Color.FromArgb(248, 250, 252); // Light gray
                textColor = Color.FromArgb(30, 41, 59); // Dark gray
                subTextColor = Color.FromArgb(100, 116, 139); // Medium gray
            }

            // Draw background
            using (SolidBrush brush = new(backgroundColor))
            {
                Rectangle bgRect = new(
                    e.Bounds.X + 10,
                    e.Bounds.Y + 4,
                    e.Bounds.Width - 20,
                    e.Bounds.Height - 8
                );
                e.Graphics.FillRectangle(brush, bgRect);
            }

            // Get item text (assuming format: "Title|SubText")
            string itemText = lstMaster.Items[e.Index].ToString();
            string[] parts = itemText.Split('|');
            string title = parts.Length > 0 ? parts[0] : itemText;
            string subText = parts.Length > 1 ? parts[1] : "";

            // Draw title
            using (Font titleFont = new("Segoe UI", 10F, FontStyle.Bold))
            using (SolidBrush titleBrush = new(textColor))
            {
                e.Graphics.DrawString(
                    title,
                    titleFont,
                    titleBrush,
                    e.Bounds.X + 25,
                    e.Bounds.Y + 15
                );
            }

            // Draw subtitle
            if (!string.IsNullOrEmpty(subText))
            {
                using Font subFont = new("Segoe UI", 8.5F, FontStyle.Regular);
                using SolidBrush subBrush = new(subTextColor);
                e.Graphics.DrawString(
                    subText,
                    subFont,
                    subBrush,
                    e.Bounds.X + 25,
                    e.Bounds.Y + 35
                );
            }

            e.DrawFocusRectangle();
        }

        #endregion

        #region Initialization

        private async Task InitializeForEntity(string entityType)
        {
            switch (entityType.ToLower())
            {
                case "packages":
                    Text = "Travel Experts - Packages";
                    lblMasterTitle.Text = "All Packages";
                    lblSectionTitle.Text = "Package Information";
                    formBuilder.BuildForm(EntityFieldConfigurations.GetPackageFields());

                    // Wire up product management controls
                    await SetupProductManagementControls();

                    break;

                case "products":
                    Text = "Travel Experts - Products";
                    lblMasterTitle.Text = "All Products";
                    lblSectionTitle.Text = "Product Information";
                    formBuilder.BuildForm(EntityFieldConfigurations.GetProductFields());
                    break;

                case "agents":
                    Text = "Travel Experts - Agents";
                    lblMasterTitle.Text = "All Agents";
                    lblSectionTitle.Text = "Agent Information";
                    //formBuilder.BuildForm(EntityFieldConfigurations.GetAgentFields());

                    var agentFields = EntityFieldConfigurations.GetAgentFields();
                    var agencyService = new AgencyService();
                    var agencies = await agencyService.GetAllAgencies();

                    //Build lookup dictionaries (city -> ID)
                    agencyLookup = agencies.ToDictionary(a => $"{a.AgncyCity} - {a.AgncyAddress}", a => a.AgencyId);

                    // Populate dropdowns with just cities (user-friendly)
                    var agencyField = agentFields.First(f => f.PropertyName == "AgencyId");
                    agencyField.DropdownItems = agencies.Select(a => $"{ a.AgncyCity } - {a.AgncyAddress}").ToList();

                    formBuilder.BuildForm(agentFields);
                    break;

                case "suppliers":
                    Text = "Travel Experts - Suppliers";
                    lblMasterTitle.Text = "All Suppliers";
                    lblSectionTitle.Text = "Supplier Information";
                    formBuilder.BuildForm(EntityFieldConfigurations.GetSupplierFields());
                    break;

                case "agencies":
                    Text = "Travel Experts - Agencies";
                    lblMasterTitle.Text = "All Agencies";
                    lblSectionTitle.Text = "Agencies Information";
                    formBuilder.BuildForm(EntityFieldConfigurations.GetAgencyFields());
                    break;

                case "product-suppliers":
                    Text = "Travel Experts - Product-Suppliers";
                    lblMasterTitle.Text = "All Product-Supplier Links";
                    lblSectionTitle.Text = "Product-Supplier Information";

                    var fields = EntityFieldConfigurations.GetProductSupplierFields();

                    var productService = new ProductService();
                    var supplierService = new SupplierService();

                    var products = await productService.GetAllProducts();
                    var suppliers = await supplierService.GetAllSuppliers();

                    // Build lookup dictionaries (name -> ID)
                    productLookup = products.ToDictionary(p => p.ProdName, p => p.ProductId);
                    supplierLookup = suppliers.ToDictionary(s => s.SupName, s => s.SupplierId);

                    // Populate dropdowns with just names (user-friendly)
                    var productField = fields.First(f => f.PropertyName == "ProductId");
                    productField.DropdownItems = products.Select(p => p.ProdName).ToList();

                    var supplierField = fields.First(f => f.PropertyName == "SupplierId");
                    supplierField.DropdownItems = suppliers.Select(s => s.SupName).ToList();

                    formBuilder.BuildForm(fields);
                    break;
            }
        }

        #endregion

        #region Data Loading

        private async Task LoadAllItemsToListAsync()
        {
            try
            {
                switch (currentEntityType.ToLower())
                {
                    case "packages":
                        var packageService = currentService as IPackageService;
                        var packages = await packageService.GetAllPackagesAsync();
                        foreach (var pkg in packages)
                        {
                            string display = $"{pkg.PkgName}|{pkg.PkgStartDate:MMM d} - {pkg.PkgEndDate:MMM d, yyyy}";
                            lstMaster.Items.Add(new ListItem { Display = display, Data = pkg });
                        }
                        break;

                    case "products":
                        var productService = currentService as IProductService;
                        var products = await productService.GetAllProducts();
                        foreach (var prod in products)
                        {
                            string display = $"{prod.ProdName}";
                            lstMaster.Items.Add(new ListItem { Display = display, Data = prod });
                        }
                        break;

                    case "agents":
                        var agentService = currentService as IAgentService;
                        var agents = await agentService.GetAllAgents();
                        foreach (var agent in agents)
                        {
                            string display = $"{agent.AgtFirstName} {agent.AgtLastName}|{agent.AgtEmail}";
                            lstMaster.Items.Add(new ListItem { Display = display, Data = agent });
                        }
                        break;

                    case "suppliers":
                        var supplierService = currentService as ISupplierService;
                        var suppliers = await supplierService.GetAllSuppliers();
                        foreach (var supplier in suppliers)
                        {
                            string display = $"{supplier.SupName}";
                            lstMaster.Items.Add(new ListItem { Display = display, Data = supplier });
                        }
                        break;

                    case "product-suppliers":
                        var productSupplierService = currentService as IProductSupplierService;
                        var productSuppliers = await productSupplierService.GetAllAsync();
                        foreach (var ps in productSuppliers)
                        {
                            string display = $"{ps.ProductName}|{ps.SupplierName}";
                            lstMaster.Items.Add(new ListItem { Display = display, Data = ps });
                        }
                        break;

                    case "agencies":
                        var agencyService = currentService as IAgencyService;
                        var agencies = await agencyService.GetAllAgencies();
                        foreach (var agency in agencies)
                        {
                            string display = $"{agency.AgncyCity}|{agency.AgncyAddress}";
                            lstMaster.Items.Add(new ListItem { Display = display, Data = agency });
                        }
                        break;
                }

                if (lstMaster.Items.Count > 0)
                {
                    lstMaster.SelectedIndex = 0;
                    LoadDetailForSelectedItem();
                }
                else
                {
                    lblDetailMeta.Text = "No records found";
                    formBuilder.ClearForm();
                }
            }
            catch (SqlException)
            {
                MessageBox.Show($"Database connection lost while loading {currentEntityType}.",
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                lstMaster.Items.Clear();
                lblDetailMeta.Text = "Connection error";
            }
            catch (TaskCanceledException)
            {
                // Operation was cancelled, this is expected behavior
                // Don't show error message
            }
            catch (OperationCanceledException)
            {
                // Operation was cancelled, this is expected behavior
                // Don't show error message
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading {currentEntityType}: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                lstMaster.Items.Clear();
                lblDetailMeta.Text = "Error loading data";
            }
        }

        private async Task LoadDataFromDatabase()
        {
            lstMaster.Items.Clear();

            try
            {
                switch (currentEntityType.ToLower())
                {
                    case "packages":
                        var packageService = currentService as IPackageService;
                        var packages = await packageService.GetAllPackagesAsync();
                        foreach (var pkg in packages)
                        {
                            string display = $"{pkg.PkgName}|{pkg.PkgStartDate:MMM d, yyyy} - {pkg.PkgEndDate:MMM d, yyyy}";
                            lstMaster.Items.Add(new ListItem { Display = display, Data = pkg });
                        }
                        break;

                    case "products":
                        var productService = currentService as IProductService;
                        var products = await productService.GetAllProducts();
                        foreach (var prod in products)
                        {
                            string display = $"{prod.ProdName}";
                            lstMaster.Items.Add(new ListItem { Display = display, Data = prod });
                        }
                        break;

                    case "agents":
                        var agentService = currentService as IAgentService;
                        var agents = await agentService.GetAllAgents();
                        foreach (var agent in agents)
                        {
                            string display = $"{agent.AgtFirstName} {agent.AgtLastName}|{agent.AgtEmail}";
                            lstMaster.Items.Add(new ListItem { Display = display, Data = agent });
                        }
                        break;

                    case "suppliers":
                        var supplierService = currentService as ISupplierService;
                        var suppliers = await supplierService.GetAllSuppliers();
                        foreach (var supplier in suppliers)
                        {
                            string display = $"{supplier.SupName}";
                            lstMaster.Items.Add(new ListItem { Display = display, Data = supplier });
                        }
                        break;
                    case "product-suppliers":
                        var productSupplierService = currentService as IProductSupplierService;
                        var productSuppliers = await productSupplierService.GetAllAsync();
                        foreach (var ps in productSuppliers)
                        {
                            string display = $"{ps.ProductName}|{ps.SupplierName}";
                            lstMaster.Items.Add(new ListItem { Display = display, Data = ps });
                        }
                        break;
                    case "agencies":
                        var agencyService = currentService as IAgencyService;
                        var agencies = await agencyService.GetAllAgencies();
                        foreach (var agency in agencies)
                        {
                            string display = $"{agency.AgncyCity} |{agency.AgncyAddress}";
                            lstMaster.Items.Add(new ListItem { Display = display, Data = agency });
                        }
                        break;
                }

                if (lstMaster.Items.Count > 0)
                {
                    lstMaster.SelectedIndex = 0;
                    LoadDetailForSelectedItem();
                }
            }
            catch (SqlException) //If cannot connect to database
            {
                MessageBox.Show($"Database connection lost while loading {currentEntityType}.", "Try again later");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void LoadDetailForSelectedItem()
        {
            if (lstMaster.SelectedIndex < 0) return;

            ListItem selectedItem = lstMaster.SelectedItem as ListItem;
            if (selectedItem == null) return;

            currentEntity = selectedItem.Data;
            var values = new Dictionary<string, object>();

            switch (currentEntityType.ToLower())
            {
                case "packages":
                    if (selectedItem.Data is PackageDTO package)
                    {

                        values = new Dictionary<string, object>
                        {
                            { "PkgName", package.PkgName },
                            { "PkgStartDate", package.PkgStartDate },
                            { "PkgEndDate", package.PkgEndDate },
                            { "PkgBasePrice", package.PkgBasePrice.ToString("C") },
                            { "PkgAgencyCommission", package.PkgAgencyCommission.HasValue ? package.PkgAgencyCommission.Value.ToString("C") : "" },
                            { "PkgDesc", package.PkgDesc ?? "" }
                        };
                        lblDetailMeta.Text = $"Package ID: {package.PackageId}";

                        // Load products for this package
                        var productPanel = formBuilder.GetControl("PackageProducts") as Panel;
                        if (productPanel != null)
                        {
                            var lstProducts = formBuilder.FindControlByName(productPanel, "lstPackageProducts") as ListBox;
                            if (lstProducts != null)
                            {
                                await LoadPackageProducts(lstProducts);
                            }
                        }
                    }
                    break;

                case "products":
                    if (selectedItem.Data is ProductDTO product)
                    {

                        values = new Dictionary<string, object>
                        {
                            { "ProdName", product.ProdName }
                        };
                        lblDetailMeta.Text = $"Product ID: {product.ProductId}";
                    }
                    break;

                case "agents":
                    if (selectedItem.Data is AgentDTO agent)
                    {
                        values = new Dictionary<string, object>
                        {
                            { "AgtFirstName", agent.AgtFirstName },
                            { "AgtLastName", agent.AgtLastName },
                            { "AgtMiddleInitial", agent.AgtMiddleInitial },
                            { "AgtBusPhone", agent.AgtBusPhone },
                            { "AgtEmail", agent.AgtEmail },
                            { "AgtPosition", agent.AgtPosition },
                            { "AgencyId", $"{ agent.AgencyCity} - {agent.AgencyAddress}" } // Show city, not ID
                        };
                        lblDetailMeta.Text = $"Agent ID: {agent.AgentId}";
                    }
                    break;

                case "suppliers":
                    if (selectedItem.Data is SupplierDTO supplier)
                    {
                        values = new Dictionary<string, object>
                        {
                            { "SupName", supplier.SupName }
                        };
                        lblDetailMeta.Text = $"Supplier ID: {supplier.SupplierId}";
                    }
                    break;
                case "product-suppliers":
                    if (selectedItem.Data is ProductSupplierDTO ps)
                    {
                        values = new Dictionary<string, object>
                        {
                            { "ProductId", ps.ProductName },    // Show name, not ID
                            { "SupplierId", ps.SupplierName }  // Show name, not ID
                        };
                        lblDetailMeta.Text = $"Link ID: {ps.ProductSupplierId}";
                    }
                    break;

                case "agencies":
                    if (selectedItem.Data is AgencyDTO agency)
                    {
                        values = new Dictionary<string, object>
                        {
                            { "AgncyAddress", agency.AgncyAddress },
                            { "AgncyCity", agency.AgncyCity },
                            { "AgncyProv", agency.AgncyProv },
                            { "AgncyPostal", agency.AgncyPostal },
                            { "AgncyCountry", agency.AgncyCountry },
                            { "AgncyPhone", agency.AgncyPhone },
                            { "AgncyFax", agency.AgncyFax }
                        };
                        lblDetailMeta.Text = $"Agency ID: {agency.AgencyId}";
                    }
                    break;
            }

            formBuilder.SetAllValues(values);
        }

        #endregion


        #region Helper Methods

        private decimal ParseDecimal(string value)
        {
            string cleaned = value.Replace("$", "").Replace(",", "").Trim();
            return decimal.Parse(cleaned);
        }

        #endregion

        #region Nested Classes

        // Helper class
        private class ListItem
        {
            public string Display { get; set; }
            public object Data { get; set; }
            public override string ToString() => Display;
        }

        private class ProductListItem
        {
            public string Display { get; set; }
            public int ProductSupplierId { get; set; }
            public override string ToString() => Display;
        }

        #endregion
    }
}