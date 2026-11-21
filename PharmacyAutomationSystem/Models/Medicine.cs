using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacyAutomationSystem.Models;

public class Medicine
{
    public int MedicineId { get; set; }

    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(150)]
    public string? GenericName { get; set; }

    [StringLength(80)]
    public string? Category { get; set; }

    [Required, StringLength(80)]
    public string BatchNumber { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, 9999999)]
    public decimal PurchasePrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, 9999999)]
    public decimal SellingPrice { get; set; }

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(0, int.MaxValue)]
    public int ReorderLevel { get; set; } = 10;

    [DataType(DataType.Date)]
    public DateTime ExpiryDate { get; set; }

    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    public ICollection<StockEntry> StockEntries { get; set; } = new List<StockEntry>();
}
