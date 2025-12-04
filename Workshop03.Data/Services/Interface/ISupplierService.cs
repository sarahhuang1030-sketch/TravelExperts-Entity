namespace Workshop03.Data.Services.Interface
{
    public interface ISupplierService
    {
        Task<IEnumerable<SupplierDTO>> GetAllSuppliers();
        Task<SupplierDTO?> GetSupplierById(int supplierId);
        Task<SupplierDTO> CreateSupplier(SupplierDTO supplier);
        Task<SupplierDTO?> UpdateSupplier(int supplierId, SupplierDTO supplier);
        Task<bool> DeleteSupplier(int supplierId);

        Task<int> GetCount();
    }
}
