# Graph Report - .  (2026-07-16)

## Corpus Check
- Corpus is ~8,866 words - fits in a single context window. You may not need a graph.

## Summary
- 304 nodes · 415 edges · 38 communities (29 shown, 9 thin omitted)
- Extraction: 95% EXTRACTED · 5% INFERRED · 0% AMBIGUOUS · INFERRED: 22 edges (avg confidence: 0.82)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- EF Core Migrations
- Data Models & DbContext
- ProductsController Dependencies
- Controller Namespaces
- Registration Page
- CheckoutController Dependencies
- Service Architecture (Docs)
- Login Page
- PurchasesController Dependencies
- Launch Profiles
- Core Tech Stack (Docs)
- NuGet Dependencies
- HomeController
- LocalFileService
- CloudFileService
- Identity Area Imports
- Products List View
- jQuery Licenses
- Login Page Model
- Register Page Model
- Account Area Imports
- Create Product View
- Delete Product View
- Edit Product View
- Purchases List View
- Anti-Forgery Convention

## God Nodes (most connected - your core abstractions)
1. `Product` - 20 edges
2. `RegisterModel` - 16 edges
3. `DigitalMarketplace.Services` - 16 edges
4. `DigitalMarketplace.Models` - 13 edges
5. `ProductsController` - 10 edges
6. `LoginModel` - 9 edges
7. `DigitalMarketplace.Data` - 9 edges
8. `ApplicationDbContext` - 9 edges
9. `IProductService` - 9 edges
10. `CheckoutController` - 8 edges

## Surprising Connections (you probably didn't know these)
- `ASP.NET Core Identity Scaffolding (Microsoft docs ref)` --semantically_similar_to--> `ASP.NET Core Identity`  [INFERRED] [semantically similar]
  ScaffoldingReadMe.txt → AGENTS.md
- `CheckoutController` --references--> `ApplicationDbContext`  [EXTRACTED]
  Controllers/CheckoutController.cs → Data/ApplicationDbContext.cs
- `PurchasesController` --references--> `IProductService`  [EXTRACTED]
  Controllers/PurchasesController.cs → Services/IProductService.cs
- `RegisterModel` --references--> `IAuthService`  [EXTRACTED]
  Areas/Identity/Pages/Account/Register.cshtml.cs → Services/IAuthService.cs
- `CheckoutController` --references--> `IPaymentService`  [EXTRACTED]
  Controllers/CheckoutController.cs → Services/IPaymentService.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **IFileService Strategy Pattern Implementations** — agents_ifileservice, agents_localfileservice, agents_cloudfileservice, agents_storagesettings [EXTRACTED 1.00]
- **Payment Flow Participants** — agents_checkoutcontroller, agents_ipaymentservice, agents_mockpaymentservice, agents_purchaseservice, agents_payment_flow [EXTRACTED 1.00]
- **Frontend Dependencies under MIT License** — wwwroot_lib_jquery_license_mit, wwwroot_lib_jquery_validation_license_mit, wwwroot_lib_jquery_validation_unobtrusive_license_mit [INFERRED 0.95]

## Communities (38 total, 9 thin omitted)

### Community 0 - "EF Core Migrations"
Cohesion: 0.07
Nodes (17): DigitalMarketplace.Migrations, Migration, MigrationBuilder, ModelBuilder, InitialCreate, InitialCreate, MigrationBuilder, ModelBuilder (+9 more)

### Community 1 - "Data Models & DbContext"
Cohesion: 0.09
Nodes (22): ApplicationDbContext, DbSet, IdentityDbContext, DateTime, Guid, Product, DateTime, Guid (+14 more)

### Community 2 - "ProductsController Dependencies"
Cohesion: 0.15
Nodes (17): ActionName, Authorize, Guid, HttpPost, IActionResult, IFormFile, Task, UserManager (+9 more)

### Community 3 - "Controller Namespaces"
Cohesion: 0.11
Nodes (11): DigitalMarketplace.Controllers, DigitalMarketplace.Models, DigitalMarketplace.Services, DigitalMarketplace.Data, DigitalMarketplace.Models, ErrorViewModel, IFormCollection, Task (+3 more)

### Community 4 - "Registration Page"
Cohesion: 0.10
Nodes (17): AuthenticationScheme, IActionResult, IList, ILogger, InputModel, SignInManager, Task, UserManager (+9 more)

### Community 5 - "CheckoutController Dependencies"
Cohesion: 0.18
Nodes (11): AllowAnonymous, Guid, HttpPost, IActionResult, IFormCollection, Task, UserManager, CheckoutController (+3 more)

### Community 6 - "Service Architecture (Docs)"
Cohesion: 0.13
Nodes (16): [Authorize] Controller Convention, CheckoutController, CloudFileService, IFileService Interface, IPaymentService Interface, LocalFileService, MockPaymentService, Payment Flow (Buy→Pending→Gateway→Callback→Completed/Failed) (+8 more)

### Community 7 - "Login Page"
Cohesion: 0.13
Nodes (12): AuthenticationScheme, IActionResult, IList, ILogger, InputModel, SignInManager, Task, InputModel (+4 more)

### Community 8 - "PurchasesController Dependencies"
Cohesion: 0.20
Nodes (10): Guid, IActionResult, Task, UserManager, PurchasesController, HttpGet, Guid, IEnumerable (+2 more)

### Community 9 - "Launch Profiles"
Cohesion: 0.13
Nodes (15): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, applicationUrl, commandName (+7 more)

### Community 10 - "Core Tech Stack (Docs)"
Cohesion: 0.18
Nodes (11): ApplicationDbContext, ASP.NET Core 8.0 MVC, AuthService, DigitalMarketplace Project, IAuthService Interface, ASP.NET Core Identity, Interface-based Dependency Injection, Layer Flow (Controllers→Services→EF Core→PostgreSQL) (+3 more)

### Community 11 - "NuGet Dependencies"
Cohesion: 0.22
Nodes (9): DigitalMarketplace, net8.0, Microsoft.AspNetCore.Identity.EntityFrameworkCore (8.0.*), Microsoft.AspNetCore.Identity.UI (8.0.*), Microsoft.EntityFrameworkCore.Design (8.0.*), Microsoft.EntityFrameworkCore.Tools (8.0.*), Microsoft.VisualStudio.Web.CodeGeneration.Design (8.0.0), Npgsql.EntityFrameworkCore.PostgreSQL (8.0.*) (+1 more)

### Community 12 - "HomeController"
Cohesion: 0.38
Nodes (4): Controller, IActionResult, HomeController, ResponseCache

### Community 13 - "LocalFileService"
Cohesion: 0.33
Nodes (4): IWebHostEnvironment, IFormFile, Task, LocalFileService

### Community 14 - "CloudFileService"
Cohesion: 0.40
Nodes (3): IFormFile, Task, CloudFileService

### Community 15 - "Identity Area Imports"
Cohesion: 0.50
Nodes (3): Microsoft.AspNetCore.Identity, DigitalMarketplace.Areas.Identity, DigitalMarketplace.Areas.Identity.Pages

### Community 17 - "jQuery Licenses"
Cohesion: 1.00
Nodes (3): MIT License — jQuery (OpenJS Foundation), MIT License — jQuery Validation (Jörn Zaefferer), MIT License — jQuery Validation Unobtrusive (.NET Foundation)

## Knowledge Gaps
- **51 isolated node(s):** `LoginModel`, `InputModel`, `RegisterModel`, `InputModel`, `DigitalMarketplace.Areas.Identity.Pages.Account` (+46 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **9 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `DigitalMarketplace.Services` connect `Controller Namespaces` to `Registration Page`, `CheckoutController Dependencies`, `Login Page`, `PurchasesController Dependencies`, `LocalFileService`, `CloudFileService`?**
  _High betweenness centrality (0.145) - this node is a cross-community bridge._
- **Why does `DigitalMarketplace.Data` connect `Controller Namespaces` to `EF Core Migrations`, `Data Models & DbContext`?**
  _High betweenness centrality (0.136) - this node is a cross-community bridge._
- **Why does `Product` connect `Data Models & DbContext` to `PurchasesController Dependencies`, `ProductsController Dependencies`, `Controller Namespaces`, `CheckoutController Dependencies`?**
  _High betweenness centrality (0.115) - this node is a cross-community bridge._
- **What connects `LoginModel`, `InputModel`, `RegisterModel` to the rest of the system?**
  _51 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `EF Core Migrations` be split into smaller, more focused modules?**
  _Cohesion score 0.0677361853832442 - nodes in this community are weakly interconnected._
- **Should `Data Models & DbContext` be split into smaller, more focused modules?**
  _Cohesion score 0.08712121212121213 - nodes in this community are weakly interconnected._
- **Should `Controller Namespaces` be split into smaller, more focused modules?**
  _Cohesion score 0.11384615384615385 - nodes in this community are weakly interconnected._