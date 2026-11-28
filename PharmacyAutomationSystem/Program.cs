using Microsoft.EntityFrameworkCore;
using PharmacyAutomationSystem.Data;
using PharmacyAutomationSystem.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddDbContext<PharmacyDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Automatically create the database and add 3 sample medicines if empty
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PharmacyDbContext>();
    db.Database.EnsureCreated();

    if (!db.Medicines.Any())
    {
        db.Medicines.AddRange(
            new Medicine
            {
                Name = "Napa Extend 665mg",
                GenericName = "Paracetamol",
                Category = "Tablet",
                BatchNumber = "BATCH-101",
                PurchasePrice = 1.50m,
                SellingPrice = 2.00m,
                Quantity = 100,
                ReorderLevel = 15,
                ExpiryDate = DateTime.Today.AddYears(1)
            },
            new Medicine
            {
                Name = "Seclo 20mg",
                GenericName = "Omeprazole",
                Category = "Capsule",
                BatchNumber = "BATCH-102",
                PurchasePrice = 4.50m,
                SellingPrice = 6.00m,
                Quantity = 80,
                ReorderLevel = 10,
                ExpiryDate = DateTime.Today.AddYears(1)
            },
            new Medicine
            {
                Name = "Fexo 120mg",
                GenericName = "Fexofenadine",
                Category = "Tablet",
                BatchNumber = "BATCH-103",
                PurchasePrice = 7.00m,
                SellingPrice = 9.00m,
                Quantity = 50,
                ReorderLevel = 10,
                ExpiryDate = DateTime.Today.AddMonths(10)
            }
        );
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();
