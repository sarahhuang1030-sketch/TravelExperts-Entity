namespace Workshop03.Data.Data.DTO
{
    public class ProductSupplierDTO
    {
        public int ProductSupplierId { get; set; }

        public int? ProductId { get; set; }
        public int? SupplierId { get; set; }

        public string? ProductName { get; set; }
        public string? SupplierName { get; set; }

        public int PackageCount { get; set; }


    }
}
