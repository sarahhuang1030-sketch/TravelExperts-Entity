using Microsoft.Data.SqlClient;
using Workshop03;
using Workshop03.Data.Services.Interface;

namespace Travel_Experts_App
{
    public partial class DashboardForm : Form
    {
        #region Fields

        private readonly PackageService _packageService = new();
        private readonly AgencyService _agencyService = new();
        private readonly AgentService _agentService = new();
        private readonly ProductService _productService = new();
        private readonly SupplierService _supplierService = new();
        private readonly ProductSupplierService _productSupplierService = new();

        #endregion

        #region Constructor

        public DashboardForm()
        {
            InitializeComponent();
            LoadCount();
        }

        #endregion

        #region Initialization



        #endregion

        #region Data Loading

        private async void LoadCount()
        {
            try
            {
                lblPackagesCount.Text = await GetCountText(_packageService.GetCount(), "Package", "Packages");
                lblAgenciesCount.Text = await GetCountText(_agencyService.GetCount(), "Agency", "Agencies");
                lblAgentsCount.Text = await GetCountText(_agentService.GetCount(), "Agent", "Agents");
                lblProductsCount.Text = await GetCountText(_productService.GetCount(), "Product", "Products");
                lblSuppliersCount.Text = await GetCountText(_supplierService.GetCount(), "Supplier", "Suppliers");
                lblProductSuppliersCount.Text = await GetCountText(_productSupplierService.GetCount(), "Product-Supplier Link", "Product-Supplier Links");
            }
            catch (SqlException)
            {
                MessageBox.Show($"Database connection lost while loading.", "Try again later");
            }
        }

        private static async Task<string> GetCountText(Task<int> countTask, string singular, string plural)
        {
            var count = await countTask;
            return $"{count} {(count == 1 ? singular : plural)}";
        }

        #endregion

        #region Paint Events

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {
            using LinearGradientBrush brush = new(
                pnlContent.ClientRectangle,
                Color.FromArgb(96, 165, 250),
                Color.FromArgb(59, 130, 246),
                LinearGradientMode.Vertical);
            e.Graphics.FillRectangle(brush, pnlContent.ClientRectangle);
        }


        #endregion

        #region Click Events

        private void cardPackages_Click(object sender, EventArgs e)
        {
            EntityDetailForm packageForm = new EntityDetailForm(_packageService, "Packages");
            packageForm.ShowDialog();
            LoadCount();
        }

        private void cardProducts_Click(object sender, EventArgs e)
        {
            EntityDetailForm productForm = new EntityDetailForm(_productService, "Products");
            productForm.ShowDialog();
            LoadCount();
        }

        private void cardAgents_Click(object sender, EventArgs e)
        {
            EntityDetailForm agentForm = new(_agentService, "agents");
            agentForm.ShowDialog();
            LoadCount();
        }

        private void cardSuppliers_Click(object sender, EventArgs e)
        {
            EntityDetailForm supplierForm = new(_supplierService, "suppliers");
            supplierForm.ShowDialog();
            LoadCount();
        }


        private void cardProductSuppliers_Click(object sender, EventArgs e)
        {
            EntityDetailForm productSupplierForm = new(_productSupplierService, "product-suppliers");
            productSupplierForm.ShowDialog();
            LoadCount();
        }

        private void cardAgencies_Click(object sender, EventArgs e)
        {
            EntityDetailForm agencyForm = new EntityDetailForm(_agencyService, "Agencies");
            agencyForm.ShowDialog();
            LoadCount();
        }
        #endregion


    }
}
