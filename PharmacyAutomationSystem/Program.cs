using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using PharmacyAutomationSystem.Data;
using PharmacyAutomationSystem.Models;

var builder = WebApplication.CreateBuilder(args);

// MVC Controllers & Views
builder.Services.AddControllersWithViews();

// Database Context (আপনার বর্তমান Program.cs-এ UseSqlServer নাকি UseSqlite আছে তা মিলিয়ে নেবেন)
builder.Services.AddDbContext<PharmacyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
        options.Cookie.Name = "ZahirPharma.Auth";
        options.Cookie.HttpOnly = true;
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

// Global Fallback Policy: Protects ALL controllers automatically (zero conflict with teammates)
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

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

// Order matters: Authentication MUST come before Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();