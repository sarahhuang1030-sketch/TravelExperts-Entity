namespace Workshop03.Data.Services
{
    /// <summary>
    /// Service class for managing product-supplier relationships including CRUD operations and validation.
    /// Handles the many-to-many relationship between products and suppliers.
    /// </summary>
    public class ProductSupplierService : IProductSupplierService
    {
        #region CRUD Methods

        /// <summary>
        /// Retrieves all product-supplier relationships from the database.
        /// </summary>
        /// <returns>A collection of all product-supplier links with their associated information.</returns>
        public async Task<IEnumerable<ProductSupplierDTO>> GetAllAsync()
        {
            using var context = new TravelExpertsContext();

            var result = await context.ProductsSuppliers
                .Select(ps => new ProductSupplierDTO
            {
                ProductSupplierId = ps.ProductSupplierId,
                ProductId = ps.ProductId,
                SupplierId = ps.SupplierId,
                ProductName = ps.Product!.ProdName,
                SupplierName = ps.Supplier!.SupName,
                PackageCount = ps.Packages!.Count
            })
                .ToListAsync();

            return result;
        }

        /// <summary>
        /// Retrieves a specific product-supplier relationship by its ID.
        /// </summary>
        /// <param name="productSupplierId">The unique identifier of the product-supplier link.</param>
        /// <returns>The product-supplier link if found.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the product-supplier link is not found.</exception>
        public async Task<ProductSupplierDTO?> GetByIdAsync(int productSupplierId)
        {
            using var context = new TravelExpertsContext();

            var result = await context.ProductsSuppliers
                .Where(ps => ps.ProductSupplierId == productSupplierId)
                .Select(ps => new ProductSupplierDTO
                {
                    ProductSupplierId = ps.ProductSupplierId,
                    ProductId = ps.ProductId,
                    SupplierId = ps.SupplierId,
                    ProductName = ps.Product!.ProdName,
                    SupplierName = ps.Supplier!.SupName,
                    PackageCount = ps.Packages!.Count
                })
                .FirstOrDefaultAsync() ?? throw new InvalidOperationException("Product supplier not found.");

            return result;
        }

        /// <summary>
        /// Retrieves all suppliers for a specific product.
        /// </summary>
        /// <param name="productId">The unique identifier of the product.</param>
        /// <returns>A collection of product-supplier links for the specified product.</returns>
        /// <exception cref="InvalidOperationException">Thrown when no product suppliers are found for the given product ID.</exception>
        public Task<IEnumerable<ProductSupplierDTO>> GetByProductId(int productId)
        {
            using var context = new TravelExpertsContext();

            var result = context.ProductsSuppliers
                .Where(ps => ps.ProductId == productId)
                .Select(ps => new ProductSupplierDTO
                {
                    ProductSupplierId = ps.ProductSupplierId,
                    ProductId = ps.ProductId,
                    SupplierId = ps.SupplierId,
                    ProductName = ps.Product!.ProdName,
                    SupplierName = ps.Supplier!.SupName,
                    PackageCount = ps.Packages!.Count
                })
                .AsEnumerable() ?? throw new InvalidOperationException("No product suppliers found for the given product ID.");

            return Task.FromResult(result);
        }

        /// <summary>
        /// Retrieves all products for a specific supplier.
        /// </summary>
        /// <param name="supplierId">The unique identifier of the supplier.</param>
        /// <returns>A collection of product-supplier links for the specified supplier.</returns>
        /// <exception cref="InvalidOperationException">Thrown when no product suppliers are found for the given supplier ID.</exception>
        public Task<IEnumerable<ProductSupplierDTO>> GetBySupplierId(int supplierId)
        {
            using var context = new TravelExpertsContext();
            var result = context.ProductsSuppliers
                .Where(ps => ps.SupplierId == supplierId)
                .Select(ps => new ProductSupplierDTO
                {
                    ProductSupplierId = ps.ProductSupplierId,
                    ProductId = ps.ProductId,
                    SupplierId = ps.SupplierId,
                    ProductName = ps.Product!.ProdName,
                    SupplierName = ps.Supplier!.SupName,
                    PackageCount = ps.Packages!.Count
                })
                .AsEnumerable() ?? throw new InvalidOperationException("No product suppliers found for the given supplier ID.");

            return Task.FromResult(result);
        }

        /// <summary>
        /// Updates an existing product-supplier relationship.
        /// </summary>
        /// <param name="dto">The product-supplier data transfer object containing the updated information.</param>
        /// <returns>True if the update was successful; otherwise, false.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the product-supplier link is not found.</exception>
        /// <remarks>
        /// Only non-null properties in the DTO will be updated. Existing values are preserved for null properties.
        /// </remarks>
        public Task<bool> UpdateAsync(ProductSupplierDTO dto)
        {
            using var context = new TravelExpertsContext();

            var existingLink = context.ProductsSuppliers
                .FirstOrDefault(ps => ps.ProductSupplierId == dto.ProductSupplierId) ?? throw new InvalidOperationException("Product supplier link not found.");

            existingLink.ProductId = dto.ProductId ?? existingLink.ProductId;
            existingLink.SupplierId = dto.SupplierId ?? existingLink.SupplierId;

            context.ProductsSuppliers.Update(existingLink);
            var rowsAffected = context.SaveChanges();

            return Task.FromResult(rowsAffected > 0);
        }

        /// <summary>
        /// Creates a new product-supplier relationship.
        /// </summary>
        /// <param name="dto">The product-supplier data transfer object containing the link information.</param>
        /// <returns>True if the link was successfully created; otherwise, false.</returns>
        public Task<bool> AddAsync(ProductSupplierDTO dto)
        {
            using var context = new TravelExpertsContext();

            var newLink = new ProductsSupplier
            {
                ProductId = dto.ProductId,
                SupplierId = dto.SupplierId
            };

            context.ProductsSuppliers.Add(newLink);
            var rowsAffected = context.SaveChanges();
            return Task.FromResult(rowsAffected > 0);
        }

        /// <summary>
        /// Deletes a product-supplier relationship by its ID.
        /// </summary>
        /// <param name="productSupplierId">The unique identifier of the product-supplier link to delete.</param>
        /// <returns>True if the link was successfully deleted; otherwise, false.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the product-supplier link is not found.</exception>
        public Task<bool> DeleteAsync(int productSupplierId)
        {
            using var context = new TravelExpertsContext();

            var existingLink = context.ProductsSuppliers
                .FirstOrDefault(ps => ps.ProductSupplierId == productSupplierId) ?? throw new InvalidOperationException("Product supplier link not found.");

            context.ProductsSuppliers.Remove(existingLink);
            var rowsAffected = context.SaveChanges();

            return Task.FromResult(rowsAffected > 0);
        }


        #endregion

        /// <summary>
        /// Checks if a link between a specific product and supplier already exists.
        /// </summary>
        /// <param name="productId">The unique identifier of the product.</param>
        /// <param name="supplierId">The unique identifier of the supplier.</param>
        /// <returns>True if the link exists; otherwise, false.</returns>
        /// <remarks>
        /// This method should be called before creating a new product-supplier link to prevent duplicates.
        /// </remarks>
        public Task<bool> LinkExistsAsync(int productId, int supplierId)
        {
            using var context = new TravelExpertsContext();

            var exists = context.ProductsSuppliers
                .Any(ps => ps.ProductId == productId && ps.SupplierId == supplierId);

            return Task.FromResult(exists);
        }

        public Task<int> GetCount()
        {
            using var context = new TravelExpertsContext();
            var count = context.ProductsSuppliers.Count();
            return Task.FromResult(count);
        }

    }
}
