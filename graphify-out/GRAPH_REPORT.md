# Graph Report - .  (2026-07-16)

## Corpus Check
- Corpus is ~8,877 words - fits in a single context window. You may not need a graph.

## Summary
- 316 nodes · 443 edges · 40 communities (31 shown, 9 thin omitted)
- Extraction: 95% EXTRACTED · 5% INFERRED · 0% AMBIGUOUS · INFERRED: 24 edges (avg confidence: 0.82)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- Controller Namespaces
- EF Core Migrations
- ProductsController Dependencies
- Registration Page
- Service Architecture Docs
- CheckoutController Dependencies
- Login Page
- Launch Profiles
- PurchasesController Dependencies
- NuGet Dependencies
- ProductService
- PurchaseService
- HomeController
- LocalFileService
- CloudFileService
- Identity Area Imports
- Products List View
- MIT Licenses
- Login Page Model
- Register Page Model
- Account Area Imports
- Create Product View
- Delete Product View
- Edit Product View
- Purchases List View
- Anti-Forgery Convention

## God Nodes (most connected - your core abstractions)
1. `Product` - 18 edges
2. `RegisterModel` - 16 edges
3. `DigitalMarketplace.Services` - 16 edges
4. `DigitalMarketplace.Models` - 13 edges
5. `ProductsController` - 10 edges
6. `Purchase` - 10 edges
7. `LoginModel` - 9 edges
8. `CheckoutController` - 9 edges
9. `IProductService` - 9 edges
10. `IPurchaseService` - 9 edges

## Surprising Connections (you probably didn't know these)
- `ASP.NET Core Identity Scaffolding (Microsoft docs ref)` --semantically_similar_to--> `ASP.NET Core Identity`  [INFERRED] [semantically similar]
  ScaffoldingReadMe.txt → AGENTS.md
- `CheckoutController` --references--> `IPaymentService`  [EXTRACTED]
  Controllers/CheckoutController.cs → Services/IPaymentService.cs
- `PurchasesController` --references--> `IProductService`  [EXTRACTED]
  Controllers/PurchasesController.cs → Services/IProductService.cs
- `PurchasesController` --references--> `IPurchaseService`  [EXTRACTED]
  Controllers/PurchasesController.cs → Services/IPurchaseService.cs
- `ApplicationDbContext` --references--> `Product`  [EXTRACTED]
  Data/ApplicationDbContext.cs → Models/Product.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **IFileService Strategy Pattern Implementations** — agents_ifileservice, agents_localfileservice, agents_cloudfileservice, agents_storagesettings [EXTRACTED 1.00]
- **Payment Flow Participants** — agents_checkoutcontroller, agents_ipaymentservice, agents_mockpaymentservice, agents_purchaseservice, agents_payment_flow [EXTRACTED 1.00]
- **Frontend Dependencies under MIT License** — wwwroot_lib_jquery_license_mit, wwwroot_lib_jquery_validation_license_mit, wwwroot_lib_jquery_validation_unobtrusive_license_mit [INFERRED 0.95]

## Communities (40 total, 9 thin omitted)

### Community 0 - "Controller Namespaces"
Cohesion: 0.08
Nodes (18): DigitalMarketplace.Controllers, DigitalMarketplace.Settings, DigitalMarketplace.Models, DigitalMarketplace.Services, DigitalMarketplace.Data, ApplicationDbContext, DbSet, HttpClient (+10 more)

### Community 1 - "EF Core Migrations"
Cohesion: 0.07
Nodes (17): DigitalMarketplace.Migrations, Migration, MigrationBuilder, ModelBuilder, InitialCreate, InitialCreate, MigrationBuilder, ModelBuilder (+9 more)

### Community 2 - "ProductsController Dependencies"
Cohesion: 0.14
Nodes (20): ActionName, Authorize, Guid, HttpPost, IActionResult, IFormFile, Task, UserManager (+12 more)

### Community 3 - "Registration Page"
Cohesion: 0.08
Nodes (22): AuthenticationScheme, IActionResult, IList, ILogger, InputModel, SignInManager, Task, UserManager (+14 more)

### Community 4 - "Service Architecture Docs"
Cohesion: 0.08
Nodes (27): ApplicationDbContext, ASP.NET Core 8.0 MVC, [Authorize] Controller Convention, AuthService, CheckoutController, CloudFileService, DigitalMarketplace Project, IAuthService Interface (+19 more)

### Community 5 - "CheckoutController Dependencies"
Cohesion: 0.17
Nodes (13): Guid, HttpPost, IActionResult, Task, UserManager, CheckoutController, IFormCollection, IgnoreAntiforgeryToken (+5 more)

### Community 6 - "Login Page"
Cohesion: 0.13
Nodes (12): AuthenticationScheme, IActionResult, IList, ILogger, InputModel, SignInManager, Task, InputModel (+4 more)

### Community 7 - "Launch Profiles"
Cohesion: 0.13
Nodes (15): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, applicationUrl, commandName (+7 more)

### Community 8 - "PurchasesController Dependencies"
Cohesion: 0.21
Nodes (9): Guid, IActionResult, Task, UserManager, PurchasesController, DigitalMarketplace.Models, HttpGet, System.IO (+1 more)

### Community 9 - "NuGet Dependencies"
Cohesion: 0.22
Nodes (9): DigitalMarketplace, net8.0, Microsoft.AspNetCore.Identity.EntityFrameworkCore (8.0.*), Microsoft.AspNetCore.Identity.UI (8.0.*), Microsoft.EntityFrameworkCore.Design (8.0.*), Microsoft.EntityFrameworkCore.Tools (8.0.*), Microsoft.VisualStudio.Web.CodeGeneration.Design (8.0.0), Npgsql.EntityFrameworkCore.PostgreSQL (8.0.*) (+1 more)

### Community 10 - "ProductService"
Cohesion: 0.36
Nodes (4): Guid, IEnumerable, Task, ProductService

### Community 11 - "PurchaseService"
Cohesion: 0.36
Nodes (4): Guid, IEnumerable, Task, PurchaseService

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

### Community 17 - "MIT Licenses"
Cohesion: 1.00
Nodes (3): MIT License — jQuery (OpenJS Foundation), MIT License — jQuery Validation (Jörn Zaefferer), MIT License — jQuery Validation Unobtrusive (.NET Foundation)

## Knowledge Gaps
- **51 isolated node(s):** `LoginModel`, `InputModel`, `RegisterModel`, `InputModel`, `DigitalMarketplace.Areas.Identity.Pages.Account` (+46 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **9 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `DigitalMarketplace.Services` connect `Controller Namespaces` to `Registration Page`, `CheckoutController Dependencies`, `Login Page`, `PurchasesController Dependencies`, `LocalFileService`, `CloudFileService`?**
  _High betweenness centrality (0.155) - this node is a cross-community bridge._
- **Why does `DigitalMarketplace.Data` connect `Controller Namespaces` to `EF Core Migrations`?**
  _High betweenness centrality (0.133) - this node is a cross-community bridge._
- **Why does `Product` connect `ProductsController Dependencies` to `Controller Namespaces`, `Registration Page`, `CheckoutController Dependencies`, `ProductService`, `PurchaseService`?**
  _High betweenness centrality (0.099) - this node is a cross-community bridge._
- **What connects `LoginModel`, `InputModel`, `RegisterModel` to the rest of the system?**
  _51 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Controller Namespaces` be split into smaller, more focused modules?**
  _Cohesion score 0.08258258258258258 - nodes in this community are weakly interconnected._
- **Should `EF Core Migrations` be split into smaller, more focused modules?**
  _Cohesion score 0.0677361853832442 - nodes in this community are weakly interconnected._
- **Should `ProductsController Dependencies` be split into smaller, more focused modules?**
  _Cohesion score 0.13911290322580644 - nodes in this community are weakly interconnected._