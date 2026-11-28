using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyAutomationSystem.Data;
using PharmacyAutomationSystem.Models;

namespace PharmacyAutomationSystem.Controllers;

public class SalesController : Controller
{
    private readonly PharmacyDbContext _context;

    public SalesController(PharmacyDbContext context)
    {
        _context = context;
    }

    // 1. Sales History List (/Sales)
    public async Task<IActionResult> Index()
    {
        var sales = await _context.Sales
            .Include(s => s.Items)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync();

        return View(sales);
    }

    // 2. New Sale / Billing Page (GET: /Sales/Create)
    public async Task<IActionResult> Create()
    {
        ViewBag.Medicines = await _context.Medicines
            .Where(m => m.Quantity > 0 && m.ExpiryDate >= DateTime.Today)
            .OrderBy(m => m.Name)
            .ToListAsync();

        return View();
    }

    // 3. Process Sale, Generate Invoice & Reduce Stock (POST: /Sales/Create)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string? customerName, List<int> medicineIds, List<int> quantities)
    {
        if (medicineIds == null || quantities == null || medicineIds.Count == 0)
        {
            ModelState.AddModelError("", "Please select at least one medicine.");
            ViewBag.Medicines = await _context.Medicines
                .Where(m => m.Quantity > 0 && m.ExpiryDate >= DateTime.Today)
                .OrderBy(m => m.Name)
                .ToListAsync();
            return View();
        }

        // Combine duplicate rows if the same medicine was selected twice
        var requestedItems = new Dictionary<int, int>();
        for (int i = 0; i < medicineIds.Count; i++)
        {
            int medId = medicineIds[i];
            int qty = (i < quantities.Count) ? quantities[i] : 0;

            if (medId > 0 && qty > 0)
            {
                if (requestedItems.ContainsKey(medId))
                    requestedItems[medId] += qty;
                else
                    requestedItems[medId] = qty;
            }
        }

        if (requestedItems.Count == 0)
        {
            ModelState.AddModelError("", "Please select a valid medicine and quantity greater than 0.");
            ViewBag.Medicines = await _context.Medicines
                .Where(m => m.Quantity > 0 && m.ExpiryDate >= DateTime.Today)
                .OrderBy(m => m.Name)
                .ToListAsync();
            return View();
        }

        var medicines = await _context.Medicines
            .Where(m => requestedItems.Keys.Contains(m.MedicineId))
            .ToListAsync();

        var sale = new Sale
        {
            InvoiceNumber = $"INV-{DateTime.Now:yyyyMMddHHmmss}",
            SaleDate = DateTime.Now,
            CustomerName = string.IsNullOrWhiteSpace(customerName) ? "Walk-in Customer" : customerName.Trim(),
            TotalAmount = 0m
        };

        foreach (var entry in requestedItems)
        {
            var medicine = medicines.FirstOrDefault(m => m.MedicineId == entry.Key);
            if (medicine == null)
            {
                ModelState.AddModelError("", "One of the selected medicines was not found.");
                ViewBag.Medicines = await _context.Medicines
                    .Where(m => m.Quantity > 0 && m.ExpiryDate >= DateTime.Today)
                    .OrderBy(m => m.Name)
                    .ToListAsync();
                return View();
            }

            if (medicine.Quantity < entry.Value)
            {
                ModelState.AddModelError("", $"Insufficient stock for {medicine.Name}. Available: {medicine.Quantity}.");
                ViewBag.Medicines = await _context.Medicines
                    .Where(m => m.Quantity > 0 && m.ExpiryDate >= DateTime.Today)
                    .OrderBy(m => m.Name)
                    .ToListAsync();
                return View();
            }

            decimal subtotal = medicine.SellingPrice * entry.Value;

            sale.Items.Add(new SaleItem
            {
                MedicineId = medicine.MedicineId,
                Quantity = entry.Value,
                UnitPrice = medicine.SellingPrice,
                Subtotal = subtotal
            });

            sale.TotalAmount += subtotal;

            // Automatically reduce medicine stock
            medicine.Quantity -= entry.Value;
        }

        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Invoice), new { id = sale.SaleId });
    }

    // 4. Printable Customer Invoice (/Sales/Invoice/5)
    public async Task<IActionResult> Invoice(int id)
    {
        var sale = await _context.Sales
            .Include(s => s.Items)
            .ThenInclude(i => i.Medicine)
            .FirstOrDefaultAsync(s => s.SaleId == id);

        if (sale == null)
            return NotFound();

        return View(sale);
    }
} 