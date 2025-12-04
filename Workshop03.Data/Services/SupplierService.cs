namespace Workshop03.Data.Services
{
    /// <summary>
    /// Service class for managing supplier operations including CRUD operations.
    /// </summary>
    public class SupplierService : ISupplierService
    {
        /// <summary>
        /// Retrieves all suppliers from the database.
        /// </summary>
        /// <returns>A collection of all suppliers.</returns>
        public Task<IEnumerable<SupplierDTO>> GetAllSuppliers()
        {
            using var context = new TravelExpertsContext();

            var suppliers = context.Suppliers
                .Select(s => new SupplierDTO
                {
                    SupplierId = s.SupplierId,
                    SupName = s.SupName
                })
                .ToList();
            return Task.FromResult<IEnumerable<SupplierDTO>>(suppliers);

        }

        /// <summary>
        /// Retrieves a specific supplier by their ID.
        /// </summary>
        /// <param name="supplierId">The unique identifier of the supplier.</param>
        /// <returns>The supplier if found; otherwise, null.</returns>
        public Task<SupplierDTO?> GetSupplierById(int supplierId)
        {
            using var context = new TravelExpertsContext();

            var supplier = context.Suppliers
                .Where(s => s.SupplierId == supplierId)
                .Select(s => new SupplierDTO
                {
                    SupplierId = s.SupplierId,
                    SupName = s.SupName
                })
                .FirstOrDefault();

            return Task.FromResult(supplier);
        }

        /// <summary>
        /// Updates an existing supplier with new information.
        /// </summary>
        /// <param name="supplierId">The unique identifier of the supplier to update.</param>
        /// <param name="supplier">The supplier data transfer object containing the updated information.</param>
        /// <returns>The updated supplier if found; otherwise, null.</returns>
        /// <exception cref="Exception">Thrown when the supplier is not found.</exception>
        /// <remarks>
        /// Only non-null properties in the supplier parameter will be updated. Existing values are preserved for null properties.
        /// </remarks>
        public Task<SupplierDTO?> UpdateSupplier(int supplierId, SupplierDTO supplier)
        {
            using var context = new TravelExpertsContext();

            if (context.Suppliers.Any(s => s.SupplierId != supplierId && s.SupName == supplier.SupName))
            {
                throw new DbUpdateException("Supplier with the same name already exists");
            }

            var existingSupplier = context.Suppliers.Find(supplierId) ?? throw new Exception("Supplier not found");

            existingSupplier.SupName = supplier.SupName ?? existingSupplier.SupName;
            context.SaveChanges();

            var updatedSupplier = new SupplierDTO
            {
                SupplierId = existingSupplier.SupplierId,
                SupName = existingSupplier.SupName
            };

            return Task.FromResult<SupplierDTO?>(updatedSupplier);


        }

        /// <summary>
        /// Creates a new supplier in the database.
        /// </summary>
        /// <param name="supplier">The supplier data transfer object containing the supplier information.</param>
        /// <returns>The created supplier with the assigned SupplierId.</returns>
        /// <exception cref="DbUpdateException">Thrown when a supplier with the same name already exists.</exception>
        public Task<SupplierDTO> CreateSupplier(SupplierDTO supplier)
        {
            using var context = new TravelExpertsContext();

            if (context.Suppliers.Any(s => s.SupName == supplier.SupName))
            {
                throw new DbUpdateException("Supplier with the same name already exists");
            }

            var newSupplier = new Supplier
            {
                SupName = supplier.SupName
            };

            context.Suppliers.Add(newSupplier);
            context.SaveChanges();

            var createdSupplier = new SupplierDTO
            {
                SupplierId = newSupplier.SupplierId,
                SupName = newSupplier.SupName
            };
            return Task.FromResult(createdSupplier);
        }



        /// <summary>
        /// Deletes a supplier from the database by their ID.
        /// </summary>
        /// <param name="supplierId">The unique identifier of the supplier to delete.</param>
        /// <returns>True if the supplier was successfully deleted.</returns>
        /// <exception cref="DbUpdateException">Thrown when the supplier is not found.</exception>
        public Task<bool> DeleteSupplier(int supplierId)
        {
            using var context = new TravelExpertsContext();
            var supplier = context.Suppliers.Find(supplierId) ?? throw new DbUpdateException("Supplier not found");

            context.Suppliers.Remove(supplier);
            context.SaveChanges();

            return Task.FromResult(true);
        }

        public Task<int> GetCount()
        {
            using var context = new TravelExpertsContext();
            int count = context.Suppliers.Count();
            return Task.FromResult(count);
        }

    }
}
