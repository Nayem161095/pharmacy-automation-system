using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PharmacyAutomationSystem.Data;
using PharmacyAutomationSystem.Models;

namespace PharmacyAutomationSystem.Controllers
{
    public class MedicinesController : Controller
    {
        private readonly PharmacyDbContext _context;

        public MedicinesController(PharmacyDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // MEDICINE LIST, SEARCH AND FILTER
        // ==========================================

        public async Task<IActionResult> Index(
            string? search,
            string? category,
            string? stock,
            string? expiry)
        {
            var today = DateTime.Today;
            var nearExpiryDate = today.AddDays(30);

            var medicines = _context.Medicines
                .Include(m => m.Supplier)
                .AsNoTracking()
                .AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                medicines = medicines.Where(m =>
                    m.Name.Contains(search) ||
                    (m.GenericName != null &&
                     m.GenericName.Contains(search)) ||
                    m.BatchNumber.Contains(search));
            }

            // Category filter
            if (!string.IsNullOrWhiteSpace(category))
            {
                medicines = medicines.Where(m =>
                    m.Category == category);
            }

            // Stock filter
            switch (stock)
            {
                case "in-stock":
                    medicines = medicines.Where(m =>
                        m.Quantity > m.ReorderLevel);
                    break;

                case "low-stock":
                    medicines = medicines.Where(m =>
                        m.Quantity > 0 &&
                        m.Quantity <= m.ReorderLevel);
                    break;

                case "out-of-stock":
                    medicines = medicines.Where(m =>
                        m.Quantity == 0);
                    break;
            }

            // Expiry filter
            switch (expiry)
            {
                case "expired":
                    medicines = medicines.Where(m =>
                        m.ExpiryDate < today);
                    break;

                case "near-expiry":
                    medicines = medicines.Where(m =>
                        m.ExpiryDate >= today &&
                        m.ExpiryDate <= nearExpiryDate);
                    break;

                case "valid":
                    medicines = medicines.Where(m =>
                        m.ExpiryDate > nearExpiryDate);
                    break;
            }

            // Dashboard statistics
            ViewBag.TotalMedicines =
                await _context.Medicines.CountAsync();

            ViewBag.InStock =
                await _context.Medicines.CountAsync(m =>
                    m.Quantity > 0);

            ViewBag.LowStock =
                await _context.Medicines.CountAsync(m =>
                    m.Quantity > 0 &&
                    m.Quantity <= m.ReorderLevel);

            ViewBag.OutOfStock =
                await _context.Medicines.CountAsync(m =>
                    m.Quantity == 0);

            ViewBag.Expired =
                await _context.Medicines.CountAsync(m =>
                    m.ExpiryDate < today);

            ViewBag.NearExpiry =
                await _context.Medicines.CountAsync(m =>
                    m.ExpiryDate >= today &&
                    m.ExpiryDate <= nearExpiryDate);

            // Filter options
            ViewBag.Categories = await _context.Medicines
                .Where(m =>
                    m.Category != null &&
                    m.Category != "")
                .Select(m => m.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.Category = category;
            ViewBag.Stock = stock;
            ViewBag.Expiry = expiry;

            return View(await medicines
                .OrderBy(m => m.Name)
                .ToListAsync());
        }

        // ==========================================
        // MEDICINE DETAILS
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var medicine = await _context.Medicines
                .Include(m => m.Supplier)
                .AsNoTracking()
                .FirstOrDefaultAsync(m =>
                    m.MedicineId == id);

            if (medicine == null)
                return NotFound();

            ViewBag.SalesCount =
                await _context.SaleItems.CountAsync(s =>
                    s.MedicineId == id);

            ViewBag.StockEntriesCount =
                await _context.StockEntries.CountAsync(s =>
                    s.MedicineId == id);

            return View(medicine);
        }

        // ==========================================
        // CREATE MEDICINE - GET
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadSuppliers();

            var medicine = new Medicine
            {
                ReorderLevel = 10,
                Quantity = 0,
                ExpiryDate = DateTime.Today.AddYears(1)
            };

            return View(medicine);
        }

        // ==========================================
        // CREATE MEDICINE - POST
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Name,GenericName,Category,BatchNumber," +
                  "PurchasePrice,SellingPrice,Quantity," +
                  "ReorderLevel,ExpiryDate,SupplierId")]
            Medicine medicine)
        {
            NormalizeMedicine(medicine);

            await ValidateMedicine(medicine);

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Medicines.Add(medicine);
                    await _context.SaveChangesAsync();

                    TempData["Success"] =
                        "Medicine added successfully.";

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("",
                        "Unable to save medicine. Please try again.");
                }
            }

            await LoadSuppliers(medicine.SupplierId);

            return View(medicine);
        }

        // ==========================================
        // EDIT MEDICINE - GET
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var medicine = await _context.Medicines
                .AsNoTracking()
                .FirstOrDefaultAsync(m =>
                    m.MedicineId == id);

            if (medicine == null)
                return NotFound();

            await LoadSuppliers(medicine.SupplierId);

            return View(medicine);
        }

        // ==========================================
        // EDIT MEDICINE - POST
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("MedicineId,Name,GenericName,Category," +
                  "BatchNumber,PurchasePrice,SellingPrice," +
                  "ReorderLevel,ExpiryDate,SupplierId")]
            Medicine medicine)
        {
            if (id != medicine.MedicineId)
                return NotFound();

            var existingMedicine =
                await _context.Medicines.FindAsync(id);

            if (existingMedicine == null)
                return NotFound();

            // Preserve quantity managed by Stock and Sales
            medicine.Quantity = existingMedicine.Quantity;

            NormalizeMedicine(medicine);

            await ValidateMedicine(medicine);

            if (ModelState.IsValid)
            {
                existingMedicine.Name = medicine.Name;

                existingMedicine.GenericName =
                    medicine.GenericName;

                existingMedicine.Category =
                    medicine.Category;

                existingMedicine.BatchNumber =
                    medicine.BatchNumber;

                existingMedicine.PurchasePrice =
                    medicine.PurchasePrice;

                existingMedicine.SellingPrice =
                    medicine.SellingPrice;

                existingMedicine.ReorderLevel =
                    medicine.ReorderLevel;

                existingMedicine.ExpiryDate =
                    medicine.ExpiryDate;

                existingMedicine.SupplierId =
                    medicine.SupplierId;

                try
                {
                    await _context.SaveChangesAsync();

                    TempData["Success"] =
                        "Medicine updated successfully.";

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await MedicineExists(id))
                        return NotFound();

                    ModelState.AddModelError("",
                        "The medicine was modified. Please try again.");
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("",
                        "Unable to update medicine. Please try again.");
                }
            }

            await LoadSuppliers(medicine.SupplierId);

            return View(medicine);
        }

        // ==========================================
        // DELETE MEDICINE - GET
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var medicine = await _context.Medicines
                .Include(m => m.Supplier)
                .AsNoTracking()
                .FirstOrDefaultAsync(m =>
                    m.MedicineId == id);

            if (medicine == null)
                return NotFound();

            ViewBag.HasHistory =
                await HasMedicineHistory(medicine.MedicineId);

            return View(medicine);
        }

        // ==========================================
        // DELETE MEDICINE - POST
        // ==========================================

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var medicine =
                await _context.Medicines.FindAsync(id);

            if (medicine == null)
                return NotFound();

            // Protect existing sales and stock records
            if (await HasMedicineHistory(id))
            {
                TempData["Error"] =
                    "This medicine cannot be deleted because " +
                    "it has existing sales or stock history.";

                return RedirectToAction(nameof(Index));
            }

            // Prevent accidental deletion of available stock
            if (medicine.Quantity > 0)
            {
                TempData["Error"] =
                    "This medicine cannot be deleted while " +
                    "stock is available.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Medicines.Remove(medicine);
                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Medicine deleted successfully.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Unable to delete this medicine because " +
                    "it may be linked to other records.";
            }

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // LOAD SUPPLIERS
        // ==========================================

        private async Task LoadSuppliers(
            int? selectedSupplier = null)
        {
            var suppliers = await _context.Suppliers
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .ToListAsync();

            ViewBag.Suppliers = new SelectList(
                suppliers,
                "SupplierId",
                "Name",
                selectedSupplier);
        }

        // ==========================================
        // MEDICINE VALIDATION
        // ==========================================

        private async Task ValidateMedicine(Medicine medicine)
        {
            if (string.IsNullOrWhiteSpace(medicine.Name))
            {
                ModelState.AddModelError(
                    nameof(Medicine.Name),
                    "Medicine name is required.");
            }

            if (string.IsNullOrWhiteSpace(medicine.BatchNumber))
            {
                ModelState.AddModelError(
                    nameof(Medicine.BatchNumber),
                    "Batch number is required.");
            }

            if (medicine.ExpiryDate == DateTime.MinValue)
            {
                ModelState.AddModelError(
                    nameof(Medicine.ExpiryDate),
                    "Expiry date is required.");
            }

            // Check duplicate medicine and batch
            bool duplicate = await _context.Medicines
                .AnyAsync(m =>
                    m.Name == medicine.Name &&
                    m.BatchNumber == medicine.BatchNumber &&
                    m.MedicineId != medicine.MedicineId);

            if (duplicate)
            {
                ModelState.AddModelError(
                    nameof(Medicine.BatchNumber),
                    "This medicine and batch already exist.");
            }

            // Validate supplier
            if (medicine.SupplierId.HasValue)
            {
                bool supplierExists =
                    await _context.Suppliers.AnyAsync(s =>
                        s.SupplierId == medicine.SupplierId.Value);

                if (!supplierExists)
                {
                    ModelState.AddModelError(
                        nameof(Medicine.SupplierId),
                        "Please select a valid supplier.");
                }
            }
        }

        // ==========================================
        // NORMALIZE INPUT
        // ==========================================

        private static void NormalizeMedicine(Medicine medicine)
        {
            medicine.Name =
                medicine.Name?.Trim() ?? string.Empty;

            medicine.GenericName =
                medicine.GenericName?.Trim();

            medicine.Category =
                medicine.Category?.Trim();

            medicine.BatchNumber =
                medicine.BatchNumber?.Trim() ?? string.Empty;
        }

        // ==========================================
        // CHECK MEDICINE HISTORY
        // ==========================================

        private async Task<bool> HasMedicineHistory(int id)
        {
            bool hasSales =
                await _context.SaleItems.AnyAsync(s =>
                    s.MedicineId == id);

            bool hasStock =
                await _context.StockEntries.AnyAsync(s =>
                    s.MedicineId == id);

            return hasSales || hasStock;
        }

        // ==========================================
        // CHECK MEDICINE EXISTS
        // ==========================================

        private async Task<bool> MedicineExists(int id)
        {
            return await _context.Medicines.AnyAsync(m =>
                m.MedicineId == id);
        }
    }
}