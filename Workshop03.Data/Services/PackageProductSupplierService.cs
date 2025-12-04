namespace Workshop03.Data.Services
{
    /// <summary>
    /// Service class for managing the relationship between packages and product-supplier combinations.
    /// Handles adding and removing products from packages.
    /// </summary>
    public class PackageProductSupplierService : IPackageProductSupplierService
    {
        /// <summary>
        /// Retrieves all product-supplier combinations for a specific package.
        /// </summary>
        /// <param name="packageId">The unique identifier of the package.</param>
        /// <returns>A collection of product-supplier DTOs associated with the package.</returns>
        public async Task<IEnumerable<ProductSupplierDTO>> GetProductSuppliersByPackageIdAsync(int packageId)
        {
            using var context = new TravelExpertsContext();

            var productSuppliers = await context.Packages
                .Where(p => p.PackageId == packageId)
                .SelectMany(p => p.ProductSuppliers)
                .Select(ps => new ProductSupplierDTO
                {
                    ProductSupplierId = ps.ProductSupplierId,
                    ProductId = ps.ProductId,
                    SupplierId = ps.SupplierId,
                    ProductName = ps.Product!.ProdName,
                    SupplierName = ps.Supplier!.SupName
                })
                .ToListAsync();

            return productSuppliers;
        }

        /// <summary>
        /// Adds a product-supplier combination to a package.
        /// </summary>
        /// <param name="packageId">The unique identifier of the package.</param>
        /// <param name="productSupplierId">The unique identifier of the product-supplier combination.</param>
        /// <returns>True if the link was successfully created; otherwise, false.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the package or product-supplier is not found.</exception>
        public async Task<bool> AddProductSupplierToPackageAsync(int packageId, int productSupplierId)
        {
            using var context = new TravelExpertsContext();

            var package = await context.Packages
                .Include(p => p.ProductSuppliers)
                .FirstOrDefaultAsync(p => p.PackageId == packageId);

            if (package == null)
            {
                throw new InvalidOperationException($"Package with ID {packageId} not found.");
            }

            var productSupplier = await context.ProductsSuppliers
                .FirstOrDefaultAsync(ps => ps.ProductSupplierId == productSupplierId);

            if (productSupplier == null)
            {
                throw new InvalidOperationException($"Product-Supplier with ID {productSupplierId} not found.");
            }

            // Check if already linked
            if (package.ProductSuppliers.Any(ps => ps.ProductSupplierId == productSupplierId))
            {
                return false; // Already linked
            }

            package.ProductSuppliers.Add(productSupplier);
            var result = await context.SaveChangesAsync();

            return result > 0;
        }

        /// <summary>
        /// Removes a product-supplier combination from a package.
        /// </summary>
        /// <param name="packageId">The unique identifier of the package.</param>
        /// <param name="productSupplierId">The unique identifier of the product-supplier combination.</param>
        /// <returns>True if the link was successfully removed; otherwise, false.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the package is not found.</exception>
        public async Task<bool> RemoveProductSupplierFromPackageAsync(int packageId, int productSupplierId)
        {
            using var context = new TravelExpertsContext();

            var package = await context.Packages
                .Include(p => p.ProductSuppliers)
                .FirstOrDefaultAsync(p => p.PackageId == packageId);

            if (package == null)
            {
                throw new InvalidOperationException($"Package with ID {packageId} not found.");
            }

            var productSupplier = package.ProductSuppliers
                .FirstOrDefault(ps => ps.ProductSupplierId == productSupplierId);

            if (productSupplier == null)
            {
                return false; // Link doesn't exist
            }

            package.ProductSuppliers.Remove(productSupplier);
            var result = await context.SaveChangesAsync();

            return result > 0;
        }

        /// <summary>
        /// Checks if a product-supplier combination is already linked to a package.
        /// </summary>
        /// <param name="packageId">The unique identifier of the package.</param>
        /// <param name="productSupplierId">The unique identifier of the product-supplier combination.</param>
        /// <returns>True if the link exists; otherwise, false.</returns>
        public async Task<bool> PackageHasProductSupplierAsync(int packageId, int productSupplierId)
        {
            using var context = new TravelExpertsContext();

            var exists = await context.Packages
                .Where(p => p.PackageId == packageId)
                .SelectMany(p => p.ProductSuppliers)
                .AnyAsync(ps => ps.ProductSupplierId == productSupplierId);

            return exists;
        }

        /// <summary>
        /// Gets all available product-supplier combinations that are NOT already in the package.
        /// </summary>
        /// <param name="packageId">The unique identifier of the package.</param>
        /// <returns>A collection of product-supplier DTOs not in the package.</returns>
        public async Task<IEnumerable<ProductSupplierDTO>> GetAvailableProductSuppliersForPackageAsync(int packageId)
        {
            using var context = new TravelExpertsContext();

            // Get IDs of product-suppliers already in the package
            var existingProductSupplierIds = await context.Packages
                .Where(p => p.PackageId == packageId)
                .SelectMany(p => p.ProductSuppliers)
                .Select(ps => ps.ProductSupplierId)
                .ToListAsync();

            // Get all product-suppliers NOT in the package
            var availableProductSuppliers = await context.ProductsSuppliers
                .Where(ps => !existingProductSupplierIds.Contains(ps.ProductSupplierId))
                .Select(ps => new ProductSupplierDTO
                {
                    ProductSupplierId = ps.ProductSupplierId,
                    ProductId = ps.ProductId,
                    SupplierId = ps.SupplierId,
                    ProductName = ps.Product!.ProdName,
                    SupplierName = ps.Supplier!.SupName
                })
                .ToListAsync();

            return availableProductSuppliers;
        }
    }
}
