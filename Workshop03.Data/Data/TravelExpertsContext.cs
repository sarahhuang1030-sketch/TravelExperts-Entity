using System.Configuration;

namespace Workshop03.Data.Data;

public partial class TravelExpertsContext : DbContext
{
    public TravelExpertsContext()
    {
    }

    public TravelExpertsContext(DbContextOptions<TravelExpertsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Agency> Agencies { get; set; }

    public virtual DbSet<Agent> Agents { get; set; }

    public virtual DbSet<Package> Packages { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductsSupplier> ProductsSuppliers { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer(ConfigurationManager.ConnectionStrings["TravelExpertsConnection"].ConnectionString);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Agency>(entity =>
        {
            entity.Property(e => e.AgncyAddress).HasMaxLength(50);
            entity.Property(e => e.AgncyCity).HasMaxLength(50);
            entity.Property(e => e.AgncyCountry).HasMaxLength(50);
            entity.Property(e => e.AgncyFax).HasMaxLength(50);
            entity.Property(e => e.AgncyPhone).HasMaxLength(50);
            entity.Property(e => e.AgncyPostal).HasMaxLength(50);
            entity.Property(e => e.AgncyProv).HasMaxLength(50);
        });

        modelBuilder.Entity<Agent>(entity =>
        {
            entity.Property(e => e.AgtBusPhone).HasMaxLength(20);
            entity.Property(e => e.AgtEmail).HasMaxLength(50);
            entity.Property(e => e.AgtFirstName).HasMaxLength(20);
            entity.Property(e => e.AgtLastName).HasMaxLength(20);
            entity.Property(e => e.AgtMiddleInitial).HasMaxLength(5);
            entity.Property(e => e.AgtPosition).HasMaxLength(20);

            entity.HasOne(d => d.Agency).WithMany(p => p.Agents)
                .HasForeignKey(d => d.AgencyId)
                .HasConstraintName("FK_Agents_Agencies");
        });

        modelBuilder.Entity<Package>(entity =>
        {
            entity.HasKey(e => e.PackageId)
                .HasName("aaaaaPackages_PK")
                .IsClustered(false);

            entity.Property(e => e.PkgAgencyCommission)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.PkgBasePrice).HasColumnType("money");
            entity.Property(e => e.PkgDesc).HasMaxLength(50);
            entity.Property(e => e.PkgEndDate).HasColumnType("datetime");
            entity.Property(e => e.PkgName).HasMaxLength(50);
            entity.Property(e => e.PkgStartDate).HasColumnType("datetime");

            entity.HasMany(d => d.ProductSuppliers).WithMany(p => p.Packages)
                .UsingEntity<Dictionary<string, object>>(
                    "PackagesProductsSupplier",
                    r => r.HasOne<ProductsSupplier>().WithMany()
                        .HasForeignKey("ProductSupplierId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("Packages_Products_Supplie_FK01"),
                    l => l.HasOne<Package>().WithMany()
                        .HasForeignKey("PackageId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("Packages_Products_Supplie_FK00"),
                    j =>
                    {
                        j.HasKey("PackageId", "ProductSupplierId")
                            .HasName("aaaaaPackages_Products_Suppliers_PK")
                            .IsClustered(false);
                        j.ToTable("Packages_Products_Suppliers");
                        j.HasIndex(new[] { "PackageId" }, "PackagesPackages_Products_Suppliers");
                        j.HasIndex(new[] { "ProductSupplierId" }, "ProductSupplierId");
                        j.HasIndex(new[] { "ProductSupplierId" }, "Products_SuppliersPackages_Products_Suppliers");
                    });
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId)
                .HasName("aaaaaProducts_PK")
                .IsClustered(false);

            entity.HasIndex(e => e.ProductId, "ProductId");

            entity.Property(e => e.ProdName).HasMaxLength(50);
        });

        modelBuilder.Entity<ProductsSupplier>(entity =>
        {
            entity.HasKey(e => e.ProductSupplierId)
                .HasName("aaaaaProducts_Suppliers_PK")
                .IsClustered(false);

            entity.ToTable("Products_Suppliers");

            entity.HasIndex(e => e.SupplierId, "Product Supplier ID");

            entity.HasIndex(e => e.ProductId, "ProductId");

            entity.HasIndex(e => e.ProductSupplierId, "ProductSupplierId");

            entity.HasIndex(e => e.ProductId, "ProductsProducts_Suppliers1");

            entity.HasIndex(e => e.SupplierId, "SuppliersProducts_Suppliers1");

            entity.Property(e => e.ProductId).HasDefaultValue(0);

            entity.HasOne(d => d.Product).WithMany(p => p.ProductsSuppliers)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("Products_Suppliers_FK00");

            entity.HasOne(d => d.Supplier).WithMany(p => p.ProductsSuppliers)
                .HasForeignKey(d => d.SupplierId)
                .HasConstraintName("Products_Suppliers_FK01");
        });


        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.SupplierId)
                .HasName("aaaaaSuppliers_PK")
                .IsClustered(false);

            entity.HasIndex(e => e.SupplierId, "SupplierId");

            entity.Property(e => e.SupName).HasMaxLength(255);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
