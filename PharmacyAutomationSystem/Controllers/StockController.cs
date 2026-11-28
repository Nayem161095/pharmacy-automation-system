using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PharmacyAutomationSystem.Data;
using PharmacyAutomationSystem.Models;

namespace PharmacyAutomationSystem.Controllers
{
    public class StockController : Controller
    {
        private readonly PharmacyDbContext _context;

        public StockController(PharmacyDbContext context)
        {
            _context = context;
        }

        // ---------- Receive ----------
        public async Task<IActionResult> Receive()
        {
            await LoadDropdowns();
            return View(new StockEntry { DateAdded = DateTime.Today });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Receive(
            [Bind("SupplierId,MedicineId,QuantityAdded,DateAdded,Note")] StockEntry entry)
        {
            // Navigation property দুটো ফর্ম থেকে আসে না, তাই validation থেকে বাদ
            ModelState.Remove("Medicine");
            ModelState.Remove("Supplier");

            if (entry.SupplierId == 0)
                ModelState.AddModelError("SupplierId", "Please select a supplier");
            if (entry.MedicineId == 0)
                ModelState.AddModelError("MedicineId", "Please select a medicine");

            if (ModelState.IsValid)
            {
                var medicine = await _context.Medicines.FindAsync(entry.MedicineId);
                if (medicine == null)
                {
                    ModelState.AddModelError("MedicineId", "Medicine not found");
                }
                else
                {
                    using var tx = await _context.Database.BeginTransactionAsync();
                    try
                    {
                        _context.StockEntries.Add(entry);      // 1. receive রেকর্ড
                        medicine.Quantity += entry.QuantityAdded; // 2. স্টক বাড়ানো
                        await _context.SaveChangesAsync();
                        await tx.CommitAsync();

                        TempData["Success"] = $"{entry.QuantityAdded} units added to {medicine.Name}.";
                        return RedirectToAction(nameof(Inventory));
                    }
                    catch
                    {
                        await tx.RollbackAsync();
                        ModelState.AddModelError("", "Could not save. Please try again.");
                    }
                }
            }

            await LoadDropdowns();
            return View(entry);
        }

        // ---------- Inventory ----------
        public async Task<IActionResult> Inventory()
        {
            var medicines = await _context.Medicines
                .Include(m => m.Supplier)
                .OrderBy(m => m.Name)
                .ToListAsync();
            return View(medicines);
        }

        // ---------- History ----------
        public async Task<IActionResult> History()
        {
            var entries = await _context.StockEntries
                .Include(e => e.Medicine)
                .Include(e => e.Supplier)
                .OrderByDescending(e => e.DateAdded)
                .ToListAsync();
            return View(entries);
        }

        private async Task LoadDropdowns()
        {
            ViewBag.Suppliers = new SelectList(
                await _context.Suppliers.OrderBy(s => s.Name).ToListAsync(),
                "SupplierId", "Name");
            ViewBag.Medicines = new SelectList(
                await _context.Medicines.OrderBy(m => m.Name).ToListAsync(),
                "MedicineId", "Name");
        }
    }
}