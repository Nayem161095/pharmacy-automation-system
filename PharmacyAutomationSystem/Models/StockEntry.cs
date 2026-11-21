using System.ComponentModel.DataAnnotations;

namespace PharmacyAutomationSystem.Models;

public class StockEntry
{
    public int StockEntryId { get; set; }

    public int MedicineId { get; set; }
    public Medicine? Medicine { get; set; }

    public int SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    [Range(1, int.MaxValue)]
    public int QuantityAdded { get; set; }

    public DateTime DateAdded { get; set; } = DateTime.Now;

    [StringLength(250)]
    public string? Note { get; set; }
}
