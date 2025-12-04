namespace Workshop03.Data.Services
{
    /// <summary>
    /// Service class for managing travel package operations including CRUD operations and validation.
    /// </summary>
    public class PackageService : IPackageService
    {
        #region CRUD Methods

        /// <summary>
        /// Creates a new package in the database.
        /// </summary>
        /// <param name="package">The package data transfer object containing the package information.</param>
        /// <returns>The created package with the assigned PackageId.</returns>
        /// <exception cref="InvalidOperationException">Thrown when a package with the same name already exists.</exception>
        public async Task<PackageDTO> CreatePackageAsync(PackageDTO package)
        {
            using var context = new TravelExpertsContext();

            if (context.Packages.Any(r => r.PkgName == package.PkgName))
            {
                throw new DbUpdateException("A package with the same name already exists.");
            }


            var newPackage = new Package
            {
                PkgName = package.PkgName,
                PkgStartDate = package.PkgStartDate,
                PkgEndDate = package.PkgEndDate,
                PkgDesc = package.PkgDesc,
                PkgBasePrice = package.PkgBasePrice,
                PkgAgencyCommission = package.PkgAgencyCommission
            };

            await context.Packages.AddAsync(newPackage);
            await context.SaveChangesAsync();

            return new PackageDTO
            {
                PackageId = newPackage.PackageId,
                PkgName = newPackage.PkgName,
                PkgStartDate = newPackage.PkgStartDate,
                PkgEndDate = newPackage.PkgEndDate,
                PkgDesc = newPackage.PkgDesc,
                PkgBasePrice = newPackage.PkgBasePrice,
                PkgAgencyCommission = newPackage.PkgAgencyCommission
            };
        }

        /// <summary>
        /// Deletes a package from the database by its ID.
        /// </summary>
        /// <param name="packageId">The unique identifier of the package to delete.</param>
        /// <returns>True if the package was successfully deleted; otherwise, false.</returns>
        public Task<bool> DeletePackageAsync(int packageId)
        {
            using var context = new TravelExpertsContext();
            var package = context.Packages.Find(packageId);

            if (package == null)
            {
                return Task.FromResult(false);
            }

            context.Packages.Remove(package);
            context.SaveChanges();

            return Task.FromResult(true);
        }

        /// <summary>
        /// Retrieves all packages from the database.
        /// </summary>
        /// <returns>A collection of all packages.</returns>
        public async Task<IEnumerable<PackageDTO>> GetAllPackagesAsync()
        {
            using var context = new TravelExpertsContext();

            var packages = await context.Packages
                .AsNoTracking()
                .Select(p => new PackageDTO
                {
                    PackageId = p.PackageId,
                    PkgName = p.PkgName,
                    PkgStartDate = p.PkgStartDate,
                    PkgEndDate = p.PkgEndDate,
                    PkgDesc = p.PkgDesc,
                    PkgBasePrice = p.PkgBasePrice,
                    PkgAgencyCommission = p.PkgAgencyCommission
                })
                .ToListAsync();

            return packages;
        }

        /// <summary>
        /// Retrieves a specific package by its ID.
        /// </summary>
        /// <param name="packageId">The unique identifier of the package.</param>
        /// <returns>The package if found; otherwise, null.</returns>
        public async Task<PackageDTO?> GetPackageByIdAsync(int packageId)
        {
            using var context = new TravelExpertsContext();

            var package = await context.Packages.FindAsync(packageId);
            if (package == null)
            {
                return null;
            }

            return new PackageDTO
            {
                PackageId = package.PackageId,
                PkgName = package.PkgName,
                PkgStartDate = package.PkgStartDate,
                PkgEndDate = package.PkgEndDate,
                PkgDesc = package.PkgDesc,
                PkgBasePrice = package.PkgBasePrice,
                PkgAgencyCommission = package.PkgAgencyCommission
            };
        }

        /// <summary>
        /// Retrieves a package by its name.
        /// </summary>
        /// <param name="packageName">The name of the package to search for.</param>
        /// <returns>The package if found; otherwise, null.</returns>
        public Task<PackageDTO?> GetPackageByName(string packageName)
        {
            using var context = new TravelExpertsContext();

            var package = context.Packages.FirstOrDefault(p => p.PkgName == packageName);
            if (package == null)
            {
                return Task.FromResult<PackageDTO?>(null);
            }

            return Task.FromResult<PackageDTO?>(new PackageDTO
            {
                PackageId = package.PackageId,
                PkgName = package.PkgName,
                PkgStartDate = package.PkgStartDate,
                PkgEndDate = package.PkgEndDate,
                PkgDesc = package.PkgDesc,
                PkgBasePrice = package.PkgBasePrice,
                PkgAgencyCommission = package.PkgAgencyCommission
            });
        }

        /// <summary>
        /// Updates an existing package with new information.
        /// </summary>
        /// <param name="packageId">The unique identifier of the package to update.</param>
        /// <param name="package">The package data transfer object containing the updated information.</param>
        /// <returns>The updated package if found; otherwise, null.</returns>
        /// <remarks>
        /// Only non-null properties in the package parameter will be updated. Existing values are preserved for null properties.
        /// </remarks>
        public Task<PackageDTO?> UpdatePackageAsync(int packageId, PackageDTO package)
        {
            using var context = new TravelExpertsContext();

            var existingPackage = context.Packages.Find(packageId);
            if (context.Packages.Any(r => r.PkgName == package.PkgName && r.PackageId != packageId))
            {
                throw new DbUpdateException("A package with the same name already exists.");
            }

            //   var existingPackage = context.Packages.Find(packageId) ?? null;

            if (existingPackage == null) return Task.FromResult<PackageDTO?>(null);

            // Update only if provided (use null-coalescing to keep existing values)
            existingPackage.PkgName = package.PkgName ?? existingPackage.PkgName;
            existingPackage.PkgStartDate = package.PkgStartDate ?? existingPackage.PkgStartDate;
            existingPackage.PkgEndDate = package.PkgEndDate ?? existingPackage.PkgEndDate;
            existingPackage.PkgDesc = package.PkgDesc ?? existingPackage.PkgDesc;
            existingPackage.PkgBasePrice = package.PkgBasePrice > 0 ? package.PkgBasePrice : existingPackage.PkgBasePrice;
            existingPackage.PkgAgencyCommission = package.PkgAgencyCommission ?? existingPackage.PkgAgencyCommission;

            context.SaveChanges();

            return Task.FromResult<PackageDTO?>(new PackageDTO
            {
                PackageId = existingPackage.PackageId,
                PkgName = existingPackage.PkgName,
                PkgStartDate = existingPackage.PkgStartDate,
                PkgEndDate = existingPackage.PkgEndDate,
                PkgDesc = existingPackage.PkgDesc,
                PkgBasePrice = existingPackage.PkgBasePrice,
                PkgAgencyCommission = existingPackage.PkgAgencyCommission
            });
        }
        #endregion

        /// <summary>
        /// Determines if a package is currently active based on its start and end dates.
        /// </summary>
        /// <param name="packageId">The unique identifier of the package to check.</param>
        /// <returns>True if the current date falls between the package's start and end dates; otherwise, false.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the package is not found.</exception>
        public Task<bool> IsPackageActive(int packageId)
        {
            using var context = new TravelExpertsContext();

            var package = context.Packages.Find(packageId) ?? throw new InvalidOperationException("Package not found.");

            var currentDate = DateTime.Now;

            // bool isActive = package.PkgStartDate <= currentDate && package.PkgEndDate >= currentDate;

            //change to future date is active as well
            bool isActive = package.PkgEndDate >= currentDate;

            return Task.FromResult(isActive);


        }

        /// <summary>
        /// Checks if a package exists in the database.
        /// </summary>
        /// <param name="packageId">The unique identifier of the package to verify.</param>
        /// <returns>True if the package exists; otherwise, false.</returns>
        public Task<bool> PackageExists(int packageId)
        {
            using var context = new TravelExpertsContext();
            bool exists = context.Packages.Any(p => p.PackageId == packageId);
            return Task.FromResult(exists);
        }


        public Task<int> GetCount()
        {
            using var context = new TravelExpertsContext();
            int count = context.Packages.Count();
            return Task.FromResult(count);
        }

        public Task<IEnumerable<PackageDTO>> SearchPackagesAsync(string keyword)
        {
            using var context = new TravelExpertsContext();

            var results = context.Packages
                .Where(p => p.PkgName.Contains(keyword))   // simple search
                .Select(p => new PackageDTO
                {
                    PackageId = p.PackageId,
                    PkgName = p.PkgName,
                    PkgStartDate = p.PkgStartDate,
                    PkgEndDate = p.PkgEndDate,
                    PkgDesc = p.PkgDesc,
                    PkgBasePrice = p.PkgBasePrice,
                    PkgAgencyCommission = p.PkgAgencyCommission
                })
                .ToList();

            return Task.FromResult<IEnumerable<PackageDTO>>(results);
        }

    }
}
