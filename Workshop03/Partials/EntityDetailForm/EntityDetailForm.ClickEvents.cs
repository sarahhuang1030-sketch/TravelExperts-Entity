using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop03
{
    public partial class EntityDetailForm
    {
        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        //Button to submit changes on create and update
        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var values = formBuilder.GetAllValues();

                switch (currentEntityType.ToLower())
                {
                    case "packages":
                        var packageService = currentService as IPackageService;
                        ValidatePackageFields(values);
                        var packageDTO = new PackageDTO
                        {
                            PkgName = values["PkgName"].ToString(),
                            PkgStartDate = (DateTime)values["PkgStartDate"],
                            PkgEndDate = (DateTime)values["PkgEndDate"],
                            PkgBasePrice = ParseDecimal(values["PkgBasePrice"].ToString()),
                            PkgAgencyCommission = string.IsNullOrWhiteSpace(values["PkgAgencyCommission"]?.ToString())
                                ? null
                                : ParseDecimal(values["PkgAgencyCommission"].ToString()),
                            PkgDesc = values["PkgDesc"]?.ToString()
                        };

                        if (currentEntity == null)
                        {
                            // Creating new package
                            await packageService.CreatePackageAsync(packageDTO);
                            MessageBox.Show("Package created successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            // Updating existing package
                            var existingPackage = currentEntity as PackageDTO;
                            packageDTO.PackageId = existingPackage.PackageId;
                            await packageService.UpdatePackageAsync(packageDTO.PackageId, packageDTO);
                            MessageBox.Show("Package updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        break;

                    case "products":
                        var productService = currentService as IProductService;
                        ValidateProductFields(values);
                        var productDTO = new ProductDTO
                        {
                            ProdName = values["ProdName"].ToString(),
                        };

                        if (currentEntity == null)
                        {
                            // Creating new product
                            await productService.CreateProduct(productDTO);
                            MessageBox.Show("Product created successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            // Updating existing product
                            var existingProduct = currentEntity as ProductDTO;
                            productDTO.ProductId = existingProduct.ProductId;
                            await productService.UpdateProduct(productDTO.ProductId, productDTO);
                            MessageBox.Show("Product updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        break;

                    case "agents":
                        var agentService = currentService as IAgentService;

                        ValidateAgentFields(values);

                        var agentDTO = new AgentDTO
                        {
                            AgtFirstName = values["AgtFirstName"].ToString(),
                            AgtLastName = values["AgtLastName"].ToString(),
                            AgtMiddleInitial = values["AgtMiddleInitial"].ToString(),
                            AgtBusPhone = values["AgtBusPhone"].ToString(),
                            AgtEmail = values["AgtEmail"].ToString(),
                            AgtPosition = values["AgtPosition"].ToString()
                        };

                        // Get selected agencyCity from dropdowns
                        var agencyCity = values["AgencyId"]?.ToString();

                        // Validate selection
                        if (string.IsNullOrWhiteSpace(agencyCity))
                        {
                            MessageBox.Show("Agency is a required field.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Convert cities to IDs using lookup dictionaries
                        if (!agencyLookup.TryGetValue(agencyCity, out int agencyId))
                        {
                            MessageBox.Show("Selected agency is invalid.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        //Add Id to DTO
                        agentDTO.AgencyId = agencyId;


                        if (currentEntity == null)
                        {
                            // Creating new agent
                            await agentService.CreateAgent(agentDTO);
                            MessageBox.Show("Agent created successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            // Updating existing agent
                            var existingAgent = currentEntity as AgentDTO;
                            agentDTO.AgentId = existingAgent.AgentId;
                            await agentService.UpdateAgent(agentDTO.AgentId, agentDTO);
                            MessageBox.Show("Agent updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        break;

                    case "suppliers":
                        var supplierService = currentService as ISupplierService;

                        ValidateSupplierFields(values);

                        var supplierDTO = new SupplierDTO
                        {
                            SupName = values["SupName"].ToString()
                        };

                        if (currentEntity == null)
                        {
                            // Creating new supplier
                            await supplierService.CreateSupplier(supplierDTO);
                            MessageBox.Show("Supplier created successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            // Updating existing supplier
                            var existingSupplier = currentEntity as SupplierDTO;
                            supplierDTO.SupplierId = existingSupplier.SupplierId;
                            await supplierService.UpdateSupplier(supplierDTO.SupplierId, supplierDTO);
                            MessageBox.Show("Supplier updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        break;

                    case "product-suppliers":
                        var productSupplierService = currentService as IProductSupplierService;

                        // Get selected names from dropdowns
                        var productName = values["ProductId"]?.ToString();
                        var supplierName = values["SupplierId"]?.ToString();

                        // Validate selections
                        if (string.IsNullOrWhiteSpace(productName) || string.IsNullOrWhiteSpace(supplierName))
                        {
                            MessageBox.Show("Please select both a product and a supplier.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Convert names to IDs using lookup dictionaries
                        if (!productLookup.TryGetValue(productName, out int productId))
                        {
                            MessageBox.Show("Selected product is invalid.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        if (!supplierLookup.TryGetValue(supplierName, out int supplierId))
                        {
                            MessageBox.Show("Selected supplier is invalid.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        var productSupplierDTO = new ProductSupplierDTO
                        {
                            ProductId = productId,
                            SupplierId = supplierId
                        };

                        if (currentEntity == null)
                        {
                            // Creating new link
                            // Check if link already exists
                            bool linkExists = await productSupplierService.LinkExistsAsync(productId, supplierId);
                            if (linkExists)
                            {
                                MessageBox.Show("This product-supplier link already exists!", "Duplicate Link",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            await productSupplierService.AddAsync(productSupplierDTO);
                            MessageBox.Show("Product-Supplier link created successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            // Updating existing link
                            // Check if link already exists
                            bool linkExists = await productSupplierService.LinkExistsAsync(productId, supplierId);
                            if (linkExists)
                            {
                                MessageBox.Show("This product-supplier link already exists!", "Duplicate Link",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            var existingPS = currentEntity as ProductSupplierDTO;
                            productSupplierDTO.ProductSupplierId = existingPS.ProductSupplierId;
                            await productSupplierService.UpdateAsync(productSupplierDTO);
                            MessageBox.Show("Product-Supplier link updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        break;
                    case "agencies":
                        var agencyService = currentService as IAgencyService;

                        ValidateAgencyFields(values);

                        var agencyDTO = new AgencyDTO
                        {

                            AgncyAddress = values["AgncyAddress"].ToString(),
                            AgncyCity = values["AgncyCity"].ToString(),
                            AgncyProv = values["AgncyProv"].ToString(),
                            AgncyPostal = values["AgncyPostal"].ToString(),
                            AgncyPhone = values["AgncyPhone"].ToString(),
                            AgncyFax = values["AgncyFax"].ToString(),
                            AgncyCountry = values["AgncyCountry"].ToString()
                        };

                        if (currentEntity == null)
                        {
                            // Creating new agent
                            await agencyService.CreateAgency(agencyDTO);
                            MessageBox.Show("Agency created successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            // Updating existing agent
                            var existingAgency = currentEntity as AgencyDTO;
                            agencyDTO.AgencyId = existingAgency.AgencyId;
                            await agencyService.UpdateAgency(agencyDTO, agencyDTO.AgencyId);
                            MessageBox.Show("Agency updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        break;

                }

                await LoadDataFromDatabase();
            }
            catch (SqlException) //If cannot connect to database
            {
                MessageBox.Show($"Database connection lost while trying to save.", "Try again later");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Button to delete entity
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentEntity == null)
            {
                MessageBox.Show($"{currentEntityType} record must be selected to delete.");
                return;
            }

            var result = MessageBox.Show(
               "Are you sure you want to delete this record?",
               "Confirm Delete",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Warning
           );

            if (result == DialogResult.Yes)
            {
                try
                {
                    switch (currentEntityType.ToLower())
                    {
                        case "packages":
                            var packageService = currentService as IPackageService;
                            var package = currentEntity as PackageDTO;
                            await packageService.DeletePackageAsync(package.PackageId);
                            break;
                        case "products":
                            var productService = currentService as IProductService;
                            var product = currentEntity as ProductDTO;
                            await productService.DeleteProduct(product.ProductId);
                            break;

                        case "agents":
                            var agentService = currentService as IAgentService;
                            var agent = currentEntity as AgentDTO;
                            await agentService.DeleteAgent(agent.AgentId);
                            break;

                        case "suppliers":
                            var supplierService = currentService as ISupplierService;
                            var supplier = currentEntity as SupplierDTO;
                            await supplierService.DeleteSupplier(supplier.SupplierId);
                            break;
                        case "agencies":
                            var agencyService = currentService as IAgencyService;
                            var agency = currentEntity as AgencyDTO;
                            await agencyService.DeleteAgency(agency.AgencyId);
                            break;

                        case "product-suppliers":
                            var productSupplierService = currentService as IProductSupplierService;
                            var ps = currentEntity as ProductSupplierDTO;
                            await productSupplierService.DeleteAsync(ps.ProductSupplierId);
                            break;

                    }
                    MessageBox.Show("Record deleted successfully!", "Success",
                       MessageBoxButtons.OK, MessageBoxIcon.Information);

                    await LoadDataFromDatabase();
                }
                catch (DbUpdateException) //Catch exception if the entity is refrenced to other tables
                {
                    MessageBox.Show($"Cannot delete {currentEntityType} " +
                        $"because it is referenced from other tables.", "Delete aborted");
                }
                catch (SqlException) //If cannot connect to database
                {
                    MessageBox.Show($"Database connection lost while trying to delete a record.", "Try again later");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //Button to set form to add mode
        private async void btnAddNew_Click(object sender, EventArgs e)
        {
            // Clear the form
            formBuilder.ClearForm();

            // Clear current entity to indicate we're creating new
            currentEntity = null;

            switch (currentEntityType.ToLower())
            {
                case "packages":
                    //Set fields and enable editing
                    formBuilder.BuildForm(EntityFieldConfigurations.GetPackageFields());
                    // Wire up product management controls
                    await SetupProductManagementControls();
                    formBuilder.SetFieldsEnabled(true);

                    // Set default values for new package
                    var defaultValues = new Dictionary<string, object>
                    {
                        { "PkgName", "" },
                        { "PkgStartDate", DateTime.Now },
                        { "PkgEndDate", DateTime.Now.AddDays(7) },
                        { "PkgBasePrice", "$0.00" },
                        { "PkgAgencyCommission", "$0.00" },
                        { "PkgDesc", "" }
                    };
                    formBuilder.SetAllValues(defaultValues);
                    lblDetailMeta.Text = "New Package";
                    break;

                case "products":
                    //Set fields and enable editing
                    formBuilder.BuildForm(EntityFieldConfigurations.GetProductFields());
                    formBuilder.SetFieldsEnabled(true);

                    // Set default values for new product
                    defaultValues = new Dictionary<string, object>
                    {
                        { "ProdName", "" },
                    };
                    formBuilder.SetAllValues(defaultValues);
                    lblDetailMeta.Text = "New Product";
                    break;

                case "agents":
                    //Set fields and enable editing
                    // Rebuild form with dropdowns (they need to be repopulated)
                    var agentFields = EntityFieldConfigurations.GetAgentFields();
                    var agencyField = agentFields.First(f => f.PropertyName == "AgencyId");
                    agencyField.DropdownItems = agencyLookup.Keys.ToList();
                    formBuilder.BuildForm(agentFields);
                    formBuilder.SetFieldsEnabled(true);

                    // Set default values for new package
                    defaultValues = new Dictionary<string, object> //change later
                    {
                        { "AgtFirstName", "" },
                        { "AgtLastName", "" },
                        { "AgtMiddleInitial", "" },
                        { "AgtBusPhone", "" },
                        { "AgtEmail", "" },
                        { "AgtPosition", "" },
                    };

                    formBuilder.SetAllValues(defaultValues);
                    lblDetailMeta.Text = "New Agent";
                    break;

                case "suppliers":
                    //Set fields and enable editing
                    formBuilder.BuildForm(EntityFieldConfigurations.GetSupplierFields());
                    formBuilder.SetFieldsEnabled(true);

                    // Set default values for new supplier
                    defaultValues = new Dictionary<string, object>
                    {
                        { "SupName", "" }
                    };
                    formBuilder.SetAllValues(defaultValues);
                    lblDetailMeta.Text = "New Supplier";
                    break;

                case "product-suppliers":
                    // Rebuild form with dropdowns (they need to be repopulated)
                    var psFields = EntityFieldConfigurations.GetProductSupplierFields();

                    var productField = psFields.First(f => f.PropertyName == "ProductId");
                    productField.DropdownItems = productLookup.Keys.ToList();

                    var supplierField = psFields.First(f => f.PropertyName == "SupplierId");
                    supplierField.DropdownItems = supplierLookup.Keys.ToList();

                    formBuilder.BuildForm(psFields);
                    formBuilder.SetFieldsEnabled(true);

                    lblDetailMeta.Text = "New Product-Supplier Link";
                    break;
                case "agencies":
                    //Set fields and enable editing
                    formBuilder.BuildForm(EntityFieldConfigurations.GetAgencyFields());
                    formBuilder.SetFieldsEnabled(true);

                    // Set default values for new agency
                    defaultValues = new Dictionary<string, object> //change later
                    {
                        { "AgncyName", "" },
                        { "AgncyAddress", "" },
                        { "AgncyCity", "" },
                        { "AgncyProv", "" },
                        { "AgncyPostal", "" },
                        { "AgncyPhone", "" },
                        { "AgncyFax", "" },
                        { "AgncyCountry", "" }
                    };
                    formBuilder.SetAllValues(defaultValues);
                    lblDetailMeta.Text = "New Agency";
                    break;
            }

            // Deselect list item to show we're adding new
            lstMaster.SelectedIndex = -1;
        }

        //Filters entities when search text changes
        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            try
            {
                // If search is empty, show all items
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    lstMaster.Items.Clear();
                    await LoadAllItemsToListAsync();
                    return;
                }

                // Filter items based on search text
                lstMaster.Items.Clear();

                switch (currentEntityType.ToLower())
                {
                    case "packages":
                        var packageService = currentService as IPackageService;
                        var allPackages = await packageService.GetAllPackagesAsync();

                        var filteredPackages = allPackages.Where(pkg =>
                             pkg.PkgName.ToLower().Contains(searchText) ||
                             pkg.PkgDesc?.ToLower().Contains(searchText) == true
                         );

                        foreach (var pkg in filteredPackages)
                        {
                            string display = $"{pkg.PkgName}|{pkg.PkgStartDate:MMM d} - {pkg.PkgEndDate:MMM d, yyyy}";
                            lstMaster.Items.Add(new ListItem { Display = display, Data = pkg });
                        }
                        break;

                    case "products":
                        var productService = currentService as IProductService;
                        var allProducts = await productService.GetAllProducts();

                        var filteredProduct = allProducts.Where(prod =>
                            prod.ProdName.ToLower().Contains(searchText) == true
                        );

                        foreach (var prod in filteredProduct)
                        {
                            string display = $"{prod.ProdName}";
                            lstMaster.Items.Add(new ListItem { Display = display, Data = prod });
                        }
                        break;

                    case "agents":
                        var agentService = currentService as IAgentService;
                        var allAgents = await agentService.GetAllAgents();

                        var filteredAgents = allAgents.Where(agent =>
                            agent.AgtFirstName.ToLower().Contains(searchText) ||
                            agent.AgtLastName.ToLower().Contains(searchText) == true
                        );

                        foreach (var agent in filteredAgents)
                        {
                            string display = $"{agent.AgtFirstName} {agent.AgtLastName}|{agent.AgtEmail}";
                            lstMaster.Items.Add(new ListItem { Display = display, Data = agent });
                        }
                        break;

                    case "suppliers":
                        var supplierService = currentService as ISupplierService;
                        var allSuppliers = await supplierService.GetAllSuppliers();

                        var filteredSuppliers = allSuppliers.Where(supplier =>
                            supplier.SupName.ToLower().Contains(searchText) == true
                        );

                        foreach (var supplier in filteredSuppliers)
                        {
                            string display = $"{supplier.SupName}";
                            lstMaster.Items.Add(new ListItem { Display = display, Data = supplier });
                        }
                        break;

                    case "product-suppliers":
                        var productSupplierService = currentService as IProductSupplierService;
                        var allProductSuppliers = await productSupplierService.GetAllAsync();

                        var filteredPS = allProductSuppliers.Where(ps =>
                            ps.ProductName?.ToLower().Contains(searchText) == true ||
                            ps.SupplierName?.ToLower().Contains(searchText) == true
                        );

                        foreach (var ps in filteredPS)
                        {
                            string display = $"{ps.ProductName}|{ps.SupplierName}";
                            lstMaster.Items.Add(new ListItem { Display = display, Data = ps });
                        }
                        break;

                    case "agencies":
                        var agencyService = currentService as IAgencyService;
                        var allAgencies = await agencyService.GetAllAgencies();

                        var filteredAgencies = allAgencies.Where(agency =>
                            agency.AgncyCity.ToLower().Contains(searchText) == true
                        );

                        foreach (var agency in filteredAgencies)
                        {
                            string display = $"{agency.AgncyCity}|{agency.AgncyAddress}";
                            lstMaster.Items.Add(new ListItem { Display = display, Data = agency });
                        }
                        break;
                }

                // Select first item if available
                if (lstMaster.Items.Count > 0)
                {
                    lstMaster.SelectedIndex = 0;
                    LoadDetailForSelectedItem();
                }
                else
                {
                    // Clear form if no results
                    formBuilder.ClearForm();
                    switch (currentEntityType.ToLower())
                    {
                        case "packages":
                            formBuilder.BuildForm(EntityFieldConfigurations.GetPackageFields());
                            // Wire up product management controls
                            await SetupProductManagementControls();
                            break;
                        case "products":
                            formBuilder.BuildForm(EntityFieldConfigurations.GetProductFields());
                            break;
                        case "agents":
                            var agentFields = EntityFieldConfigurations.GetAgentFields();
                            var agencyField = agentFields.First(f => f.PropertyName == "AgencyId");
                            agencyField.DropdownItems = agencyLookup.Keys.ToList();
                            formBuilder.BuildForm(agentFields);
                            break;
                        case "suppliers":
                            formBuilder.BuildForm(EntityFieldConfigurations.GetSupplierFields());
                            break;
                        case "product-suppliers":
                            var psFields = EntityFieldConfigurations.GetProductSupplierFields();
                            var productField = psFields.First(f => f.PropertyName == "ProductId");
                            productField.DropdownItems = productLookup.Keys.ToList();
                            var supplierField = psFields.First(f => f.PropertyName == "SupplierId");
                            supplierField.DropdownItems = supplierLookup.Keys.ToList();
                            formBuilder.BuildForm(psFields);
                            break;
                        case "agencies":
                            formBuilder.BuildForm(EntityFieldConfigurations.GetAgencyFields());
                            break;
                    }

                    //Added this here so user can't update a random record by accident when clicking savechanges
                    //NOTE: Clicking savechanges when no result found will result in creating a new entity
                    currentEntity = null;

                    lblDetailMeta.Text = "No results found";
                }
            }
            catch (SqlException)
            {
                MessageBox.Show($"Database connection lost while searching {currentEntityType}.",
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                // Clear search text to prevent repeated errors
                txtSearch.TextChanged -= txtSearch_TextChanged;
                txtSearch.Clear();
                txtSearch.TextChanged += txtSearch_TextChanged;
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
                MessageBox.Show($"An error occurred while searching: {ex.Message}",
                    "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                // Try to reload all items
                try
                {
                    lstMaster.Items.Clear();
                    await LoadAllItemsToListAsync();
                }
                catch
                {
                    // If reload fails, just clear the list
                    lstMaster.Items.Clear();
                    formBuilder.ClearForm();
                    lblDetailMeta.Text = "Error loading data";
                }
            }
        }
    }
}
