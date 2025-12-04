namespace Workshop03.Data.Services.Interface
{
    public interface IPackageService
    {
        // CRUD Methods
        Task<IEnumerable<PackageDTO>> GetAllPackagesAsync();
        Task<PackageDTO?> GetPackageByIdAsync(int packageId);
        Task<PackageDTO?> GetPackageByName(string packageName);
        Task<PackageDTO> CreatePackageAsync(PackageDTO package);
        Task<PackageDTO?> UpdatePackageAsync(int packageId, PackageDTO package);

        Task<bool> DeletePackageAsync(int packageId);

        Task<int> GetCount();

        //new method for searching
        Task<IEnumerable<PackageDTO>> SearchPackagesAsync(string keyword);

        //Validation
        Task<bool> PackageExists(int packageId);
        Task<bool> IsPackageActive(int packageId);
    }
}
