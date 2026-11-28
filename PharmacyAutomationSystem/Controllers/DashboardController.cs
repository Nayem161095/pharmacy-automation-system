using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyAutomationSystem.Data;

namespace PharmacyAutomationSystem.Controllers;

public class DashboardController(PharmacyDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var medicineCount = await db.Medicines.CountAsync();
        var supplierCount = await db.Suppliers.CountAsync();
        var lowStockCount = await db.Medicines.CountAsync(m => m.Quantity <= m.ReorderLevel);
        var expiredCount = await db.Medicines.CountAsync(m => m.ExpiryDate < DateTime.Today);
        var healthyCount = Math.Max(0, medicineCount - lowStockCount - expiredCount);

        var salesCount = await db.Sales.CountAsync();
        var totalRevenue = await db.Sales.SumAsync(s => (decimal?)s.TotalAmount) ?? 0m;

        ViewBag.MedicineCount = medicineCount;
        ViewBag.SupplierCount = supplierCount;
        ViewBag.LowStockCount = lowStockCount;
        ViewBag.ExpiredCount = expiredCount;
        ViewBag.HealthyStockCount = healthyCount;
        ViewBag.SalesCount = salesCount;
        ViewBag.TotalRevenue = totalRevenue;

        return View();
    }
}