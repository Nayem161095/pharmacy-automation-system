using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacyAutomationSystem.Models;

public class SaleItem
{
    public int SaleItemId { get; set; }

    public int SaleId { get; set; }
    public Sale? Sale { get; set; }

    public int MedicineId { get; set; }
    public Medicine? Medicine { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Subtotal { get; set; }
}
