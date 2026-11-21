using Microsoft.EntityFrameworkCore;
using PharmacyAutomationSystem.Models;

namespace PharmacyAutomationSystem.Data;

public class PharmacyDbContext(DbContextOptions<PharmacyDbContext> options)
    : DbContext(options)
{
    public DbSet<Medicine> Medicines => Set<Medicine>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<StockEntry> StockEntries => Set<StockEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Medicine>()
            .Property(x => x.PurchasePrice).HasPrecision(18, 2);
        modelBuilder.Entity<Medicine>()
            .Property(x => x.SellingPrice).HasPrecision(18, 2);

        modelBuilder.Entity<Sale>()
            .Property(x => x.TotalAmount).HasPrecision(18, 2);

        modelBuilder.Entity<SaleItem>()
            .Property(x => x.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<SaleItem>()
            .Property(x => x.Subtotal).HasPrecision(18, 2);

        modelBuilder.Entity<Medicine>()
            .HasOne(x => x.Supplier)
            .WithMany(x => x.Medicines)
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<SaleItem>()
            .HasOne(x => x.Sale)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.SaleId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SaleItem>()
            .HasOne(x => x.Medicine)
            .WithMany(x => x.SaleItems)
            .HasForeignKey(x => x.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<StockEntry>()
            .HasOne(x => x.Medicine)
            .WithMany(x => x.StockEntries)
            .HasForeignKey(x => x.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<StockEntry>()
            .HasOne(x => x.Supplier)
            .WithMany(x => x.StockEntries)
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Sale>()
            .HasIndex(x => x.InvoiceNumber)
            .IsUnique();
    }
}
