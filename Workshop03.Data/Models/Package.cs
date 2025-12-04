namespace Workshop03.Data.Models;

public partial class Package
{
    public int PackageId { get; set; }

    public string PkgName { get; set; } = null!;

    public DateTime? PkgStartDate { get; set; }

    public DateTime? PkgEndDate { get; set; }

    public string? PkgDesc { get; set; }

    public decimal PkgBasePrice { get; set; }

    public decimal? PkgAgencyCommission { get; set; }

    public virtual ICollection<ProductsSupplier> ProductSuppliers { get; set; } = new List<ProductsSupplier>();
}
