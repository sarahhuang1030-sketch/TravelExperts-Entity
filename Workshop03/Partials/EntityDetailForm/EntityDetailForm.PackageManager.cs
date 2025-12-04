namespace Workshop03
{
    public partial class EntityDetailForm
    {
        private async Task SetupProductManagementControls()
        {
            // Get the product panel control
            Panel? productPanel = formBuilder.GetControl("PackageProducts") as Panel;
            if (productPanel == null) return;

            // Get child controls
            ComboBox? cmbProducts = formBuilder.FindControlByName(productPanel, "cmbAvailableProducts") as ComboBox;
            ListBox? lstProducts = formBuilder.FindControlByName(productPanel, "lstPackageProducts") as ListBox;
            Button? btnAdd = formBuilder.FindControlByName(productPanel, "btnAddProduct") as Button;
            Button? btnRemove = formBuilder.FindControlByName(productPanel, "btnRemoveProduct") as Button;

            if (cmbProducts == null || lstProducts == null || btnAdd == null || btnRemove == null) return;

            // Load available product-supplier combinations
            var productSuppliers = await _productSupplierServicePSM.GetAllAsync();
            productSupplierLookup.Clear();

            foreach (var ps in productSuppliers)
            {
                string display = $"{ps.ProductName} - {ps.SupplierName}";
                cmbProducts.Items.Add(display);
                productSupplierLookup[display] = ps.ProductSupplierId;
            }

            // Wire up button events
            btnAdd.Click += async (s, e) => await AddProductToPackage(cmbProducts, lstProducts);
            btnRemove.Click += async (s, e) => await RemoveProductFromPackage(lstProducts);
        }

        private async Task LoadPackageProducts(ListBox lstProducts)
        {
            if (currentEntity == null || !(currentEntity is PackageDTO package)) return;

            lstProducts.Items.Clear();
            var products = await _packageProductService.GetProductSuppliersByPackageIdAsync(package.PackageId);

            foreach (var ps in products)
            {
                string display = $"{ps.ProductName} - {ps.SupplierName}";
                lstProducts.Items.Add(new ProductListItem
                {
                    Display = display,
                    ProductSupplierId = ps.ProductSupplierId
                });
            }
        }

        private async Task AddProductToPackage(ComboBox cmbProducts, ListBox lstProducts)
        {
            if (currentEntity == null || !(currentEntity is PackageDTO package))
            {
                MessageBox.Show("Please save the package first before adding products.", "Package Not Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (cmbProducts.SelectedItem == null)
            {
                MessageBox.Show("Please select a product to add.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string selectedProduct = cmbProducts.SelectedItem.ToString();
                if (!productSupplierLookup.TryGetValue(selectedProduct, out int productSupplierId))
                {
                    MessageBox.Show("Invalid product selection.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var success = await _packageProductService.AddProductSupplierToPackageAsync(
                    package.PackageId,
                    productSupplierId
                );

                if (success)
                {
                    MessageBox.Show("Product added to package successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadPackageProducts(lstProducts);
                }
                else
                {
                    MessageBox.Show("This product is already in the package.", "Already Added",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding product: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task RemoveProductFromPackage(ListBox lstProducts)
        {
            if (currentEntity == null || !(currentEntity is PackageDTO package)) return;

            if (lstProducts.SelectedItem == null)
            {
                MessageBox.Show("Please select a product to remove.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                "Are you sure you want to remove this product from the package?",
                "Confirm Remove",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    var selectedItem = lstProducts.SelectedItem as ProductListItem;
                    if (selectedItem == null) return;

                    var success = await _packageProductService.RemoveProductSupplierFromPackageAsync(
                        package.PackageId,
                        selectedItem.ProductSupplierId
                    );

                    if (success)
                    {
                        MessageBox.Show("Product removed from package successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadPackageProducts(lstProducts);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error removing product: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


    }
}
