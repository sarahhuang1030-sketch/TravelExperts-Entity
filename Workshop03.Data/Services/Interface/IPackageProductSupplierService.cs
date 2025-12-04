namespace Workshop03.Data.Services.Interface
{
    /// <summary>
    /// Interface for managing the relationship between packages and product-supplier combinations.
    /// </summary>
    public interface IPackageProductSupplierService
    {
        /// <summary>
        /// Retrieves all product-supplier combinations for a specific package.
        /// </summary>
        /// <param name="packageId">The unique identifier of the package.</param>
        /// <returns>A collection of product-supplier DTOs associated with the package.</returns>
        Task<IEnumerable<ProductSupplierDTO>> GetProductSuppliersByPackageIdAsync(int packageId);

        /// <summary>
        /// Adds a product-supplier combination to a package.
        /// </summary>
        /// <param name="packageId">The unique identifier of the package.</param>
        /// <param name="productSupplierId">The unique identifier of the product-supplier combination.</param>
        /// <returns>True if the link was successfully created; otherwise, false.</returns>
        Task<bool> AddProductSupplierToPackageAsync(int packageId, int productSupplierId);

        /// <summary>
        /// Removes a product-supplier combination from a package.
        /// </summary>
        /// <param name="packageId">The unique identifier of the package.</param>
        /// <param name="productSupplierId">The unique identifier of the product-supplier combination.</param>
        /// <returns>True if the link was successfully removed; otherwise, false.</returns>
        Task<bool> RemoveProductSupplierFromPackageAsync(int packageId, int productSupplierId);

        /// <summary>
        /// Checks if a product-supplier combination is already linked to a package.
        /// </summary>
        /// <param name="packageId">The unique identifier of the package.</param>
        /// <param name="productSupplierId">The unique identifier of the product-supplier combination.</param>
        /// <returns>True if the link exists; otherwise, false.</returns>
        Task<bool> PackageHasProductSupplierAsync(int packageId, int productSupplierId);

        /// <summary>
        /// Gets all available product-supplier combinations that are NOT already in the package.
        /// </summary>
        /// <param name="packageId">The unique identifier of the package.</param>
        /// <returns>A collection of product-supplier DTOs not in the package.</returns>
        Task<IEnumerable<ProductSupplierDTO>> GetAvailableProductSuppliersForPackageAsync(int packageId);
    }
}
