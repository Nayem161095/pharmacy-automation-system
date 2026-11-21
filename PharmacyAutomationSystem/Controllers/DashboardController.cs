using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyAutomationSystem.Data;

namespace PharmacyAutomationSystem.Controllers;

public class DashboardController(PharmacyDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.MedicineCount = await db.Medicines.CountAsync();
        ViewBag.SupplierCount = await db.Suppliers.CountAsync();
        ViewBag.LowStockCount = await db.Medicines
            .CountAsync(m => m.Quantity <= m.ReorderLevel);
        ViewBag.ExpiredCount = await db.Medicines
            .CountAsync(m => m.ExpiryDate < DateTime.Today);

        return View();
    }
}
