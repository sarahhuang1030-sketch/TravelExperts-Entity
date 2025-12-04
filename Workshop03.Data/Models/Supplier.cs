namespace Workshop03.Data.Models;

public partial class Supplier
{
    public int SupplierId { get; set; }

    public string? SupName { get; set; }

    public virtual ICollection<ProductsSupplier> ProductsSuppliers { get; set; } = new List<ProductsSupplier>();
}
