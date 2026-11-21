using System.ComponentModel.DataAnnotations;

namespace PharmacyAutomationSystem.Models;

public class Supplier
{
    public int SupplierId { get; set; }

    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Phone { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }

    public ICollection<Medicine> Medicines { get; set; } = new List<Medicine>();
    public ICollection<StockEntry> StockEntries { get; set; } = new List<StockEntry>();
}
