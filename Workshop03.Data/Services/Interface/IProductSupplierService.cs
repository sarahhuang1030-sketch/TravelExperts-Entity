namespace Workshop03.Data.Services.Interface
{
    public interface IProductSupplierService
    {
        // Add
        Task<bool> AddAsync(ProductSupplierDTO dto);

        // Read
        Task<IEnumerable<ProductSupplierDTO>> GetAllAsync();
        Task<ProductSupplierDTO?> GetByIdAsync(int productSupplierId);
        Task<IEnumerable<ProductSupplierDTO>> GetByProductId(int productId);
        Task<IEnumerable<ProductSupplierDTO>> GetBySupplierId(int supplierId);

        //Update
        Task<bool> UpdateAsync(ProductSupplierDTO dto);

        //Delete
        Task<bool> DeleteAsync(int productSupplierId);


        // Validation
        Task<bool> LinkExistsAsync(int productId, int supplierId);

        Task<int> GetCount();

    }
}
