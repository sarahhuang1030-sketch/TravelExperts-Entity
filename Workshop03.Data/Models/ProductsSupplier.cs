namespace Workshop03.Data.Models;

public partial class ProductsSupplier
{
    public int ProductSupplierId { get; set; }

    public int? ProductId { get; set; }

    public int? SupplierId { get; set; }

    public virtual Product? Product { get; set; }

    public virtual Supplier? Supplier { get; set; }

    public virtual ICollection<Package> Packages { get; set; } = new List<Package>();
}
