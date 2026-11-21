# Pharmacy Automation System

A small ASP.NET Core MVC pharmacy management application for a Visual Programming course group project.

**Demonstration date:** 1 December 2026  
**Team size:** 5  
**Framework:** ASP.NET Core MVC (.NET 8)  
**Language:** C#  
**Database:** Microsoft SQL Server  
**ORM:** Entity Framework Core 8  
**IDE:** Visual Studio 2022

## Team structure and ownership

| Member | Role | Main ownership |
|---|---|---|
| Nayem | Team Leader & Frontend | Shared layout, dashboard, UI consistency, integration and PR reviews |
| Mahfuz | Medicine Management | `MedicinesController.cs`, `Views/Medicines/` |
| Sabreen | Sales & Billing | `SalesController.cs`, `Views/Sales/` |
| Sadiya | Supplier & Stock | `SuppliersController.cs`, `StockEntriesController.cs`, related views |
| Polin | Database & Authentication | `Models/`, `Data/`, migrations and database configuration |

**Shared-file rule:** Polin coordinates database model changes, `PharmacyDbContext.cs`, migrations and `Program.cs`. Discuss shared-file changes before editing. Only one person should create and commit migrations.

## Included in this starter

- Visual Studio solution and ASP.NET Core MVC project
- SQL Server connection configuration
- Entity Framework Core `PharmacyDbContext`
- Starter models: Medicine, Supplier, Sale, SaleItem and StockEntry
- Dashboard with live database counts
- Shared Bootstrap layout and navigation
- `.gitignore`
- GitHub collaboration workflow

The module links are placeholders until their assigned developers add the relevant controllers and views. Authentication is not implemented in this starter yet.

## Requirements

- Visual Studio 2022 with the ASP.NET and web development workload
- .NET 8 SDK
- SQL Server Express, SQL Server Developer, or LocalDB
- Git

## Run locally

1. Clone the repository.
2. Open `PharmacyAutomationSystem.sln` in Visual Studio 2022.
3. Restore NuGet packages.
4. Confirm the connection string in `PharmacyAutomationSystem/appsettings.json`.
5. Open Package Manager Console and set the Default project to `PharmacyAutomationSystem`.
6. Run:

```powershell
Add-Migration InitialCreate
Update-Database
```

Alternatively, install the EF CLI tool and run:

```bash
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef migrations add InitialCreate --project PharmacyAutomationSystem
dotnet ef database update --project PharmacyAutomationSystem
dotnet run --project PharmacyAutomationSystem
```

The default LocalDB connection is configured for a typical Windows development environment. If using SQL Server Express, change `DefaultConnection`, for example:

```text
Server=.\SQLEXPRESS;Database=PharmacyAutomationSystemDb;Trusted_Connection=True;TrustServerCertificate=True
```

Do not commit real passwords or production credentials. Use local user secrets or environment variables for private connection strings.

## Database conventions

- Primary keys use the entity name plus `Id` (for example, `MedicineId`).
- Money values use `decimal`, not `float` or `double`.
- Quantity must never become negative.
- Sales must reject expired medicines and quantities greater than available stock.
- A successful sale must update stock in the same database transaction.
- Stock receipt must record a `StockEntry` and update the medicine quantity.
- Calculate prices and totals on the server. Never trust totals submitted by the browser.

## GitHub workflow

### Branches

- `main`: stable, demonstration-ready code only.
- `develop`: integration branch.
- Feature branches: one branch per member/task.

Suggested branches:

```text
feature/ui-dashboard
feature/medicine-inventory
feature/sales-billing
feature/supplier-stock
feature/database-auth
```

### First-time repository setup (team leader)

Create a **Private** GitHub repository named `PharmacyAutomationSystem`, add all four teammates as collaborators, and push this starter project to `main`.

Create `develop` from `main`:

```bash
git checkout -b develop
git push -u origin develop
```

Protect `main` in GitHub Settings → Branches / Rulesets. Require pull requests before merging where available.

### Each developer's daily workflow

Replace `<your-feature>` with your assigned branch name:

```bash
git clone <REPOSITORY-URL>
cd PharmacyAutomationSystem
git checkout develop
git pull origin develop
git checkout -b feature/<your-feature>
```

Commit and push work:

```bash
git add .
git commit -m "feat: describe your change"
git push -u origin feature/<your-feature>
```

Open a Pull Request on GitHub with:
- **Base:** `develop`
- **Compare:** your feature branch

Request Nayem's review. Resolve feedback, then merge. Before starting the next task, update local `develop` and create a fresh feature branch.

### Collaboration rules

1. Never push directly to `main`.
2. Do not commit `bin/`, `obj/`, `.vs/`, local secrets or database files.
3. Keep each pull request focused on the assigned module.
4. Do not rename shared model properties without telling the team.
5. Coordinate changes to `Program.cs`, `PharmacyDbContext.cs` and shared models.
6. Polin owns migration creation. Other members should not independently add migrations.
7. Pull the latest `develop` before starting work.
8. Test the application before requesting review.

## Initial task checklist

- [ ] Nayem: create GitHub repository, add collaborators, push starter, create `develop`
- [ ] Mahfuz: implement medicine CRUD and search
- [ ] Sabreen: implement sales, invoice and safe stock reduction
- [ ] Sadiya: implement supplier CRUD and stock receiving
- [ ] Polin: verify SQL Server setup, create initial migration, implement authentication
- [ ] Nayem: review PRs and integrate modules
- [ ] Everyone: test the end-to-end demonstration scenario

## Demonstration scenario

1. Sign in as the administrator (after authentication is implemented).
2. Show the dashboard.
3. Add a supplier.
4. Add a medicine.
5. Receive stock.
6. Sell two units and print the invoice.
7. Verify the medicine quantity decreased by two.
8. Show low-stock and expiry information.

## Scope

This is an academic demonstration project, not a production-ready pharmacy or clinical system. Before real-world use, it would need stronger security, authorization, audit logs, backups, testing and domain-specific compliance review.
