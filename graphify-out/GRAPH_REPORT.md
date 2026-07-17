# Graph Report - C:\Main\Work\GitRepo\DigitalMarketplace  (2026-07-17)

## Corpus Check
- Corpus is ~8,932 words - fits in a single context window. You may not need a graph.

## Summary
- 325 nodes · 460 edges · 42 communities (33 shown, 9 thin omitted)
- Extraction: 94% EXTRACTED · 6% INFERRED · 0% AMBIGUOUS · INFERRED: 28 edges (avg confidence: 0.82)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- EF Core Migrations
- Identity Register Flow
- Controller & Data Core
- Checkout Payment Flow
- Product Model & IProductService
- Products Controller CRUD
- Purchases Controller
- Architecture & Conventions
- Identity Login Flow
- Launch Configuration
- Purchase Model & AamarPay
- Framework & DI Overview
- NuGet Dependencies
- PurchaseService Implementation
- Home Controller
- LocalFileService
- CloudFileService
- Identity ViewImports
- Products Listing View
- JS Library Licenses
- Login Page Model
- Register Page Model
- Identity Account Imports
- Create Product View
- Delete Product View
- Edit Product View
- Purchases Index View
- AntiForgery Convention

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
- `CheckoutController` --references--> `IPurchaseService`  [EXTRACTED]
  Controllers/CheckoutController.cs → Services/IPurchaseService.cs
- `ProductsController` --references--> `IProductService`  [EXTRACTED]
  Controllers/ProductsController.cs → Services/IProductService.cs
- `PurchasesController` --references--> `IProductService`  [EXTRACTED]
  Controllers/PurchasesController.cs → Services/IProductService.cs
- `ApplicationDbContext` --references--> `Product`  [EXTRACTED]
  Data/ApplicationDbContext.cs → Models/Product.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **IFileService Strategy Pattern Implementations** — agents_ifileservice, agents_localfileservice, agents_cloudfileservice, agents_storagesettings [EXTRACTED 1.00]
- **Payment Flow Participants** — agents_checkoutcontroller, agents_ipaymentservice, agents_mockpaymentservice, agents_purchaseservice, agents_payment_flow [EXTRACTED 1.00]
- **Frontend Dependencies under MIT License** — wwwroot_lib_jquery_license_mit, wwwroot_lib_jquery_validation_license_mit, wwwroot_lib_jquery_validation_unobtrusive_license_mit [INFERRED 0.95]

## Communities (42 total, 9 thin omitted)

### Community 0 - "EF Core Migrations"
Cohesion: 0.07
Nodes (17): DigitalMarketplace.Migrations, Migration, MigrationBuilder, ModelBuilder, InitialCreate, InitialCreate, MigrationBuilder, ModelBuilder (+9 more)

### Community 1 - "Identity Register Flow"
Cohesion: 0.08
Nodes (22): AuthenticationScheme, IActionResult, IList, ILogger, InputModel, SignInManager, Task, UserManager (+14 more)

### Community 2 - "Controller & Data Core"
Cohesion: 0.12
Nodes (12): DigitalMarketplace.Controllers, DigitalMarketplace.Settings, DigitalMarketplace.Models, DigitalMarketplace.Services, DigitalMarketplace.Data, ApplicationDbContext, DbSet, DigitalMarketplace.Models (+4 more)

### Community 3 - "Checkout Payment Flow"
Cohesion: 0.17
Nodes (15): AllowAnonymous, Guid, HttpPost, IActionResult, IFormCollection, Task, UserManager, CheckoutController (+7 more)

### Community 4 - "Product Model & IProductService"
Cohesion: 0.16
Nodes (11): DateTime, Guid, Product, Guid, IEnumerable, Task, IProductService, Guid (+3 more)

### Community 5 - "Products Controller CRUD"
Cohesion: 0.20
Nodes (13): ActionName, Authorize, Guid, HttpPost, IActionResult, IFormFile, Task, UserManager (+5 more)

### Community 6 - "Purchases Controller"
Cohesion: 0.20
Nodes (10): Guid, IActionResult, Task, UserManager, PurchasesController, HttpGet, Guid, IEnumerable (+2 more)

### Community 7 - "Architecture & Conventions"
Cohesion: 0.13
Nodes (16): [Authorize] Controller Convention, CheckoutController, CloudFileService, IFileService Interface, IPaymentService Interface, LocalFileService, MockPaymentService, Payment Flow (Buy→Pending→Gateway→Callback→Completed/Failed) (+8 more)

### Community 8 - "Identity Login Flow"
Cohesion: 0.13
Nodes (12): AuthenticationScheme, IActionResult, IList, ILogger, InputModel, SignInManager, Task, InputModel (+4 more)

### Community 9 - "Launch Configuration"
Cohesion: 0.13
Nodes (15): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, applicationUrl, commandName (+7 more)

### Community 10 - "Purchase Model & AamarPay"
Cohesion: 0.14
Nodes (10): HttpClient, DateTime, Guid, Purchase, IFormCollection, IsSuccessful, Task, TransactionId (+2 more)

### Community 11 - "Framework & DI Overview"
Cohesion: 0.18
Nodes (11): ApplicationDbContext, ASP.NET Core 8.0 MVC, AuthService, DigitalMarketplace Project, IAuthService Interface, ASP.NET Core Identity, Interface-based Dependency Injection, Layer Flow (Controllers→Services→EF Core→PostgreSQL) (+3 more)

### Community 12 - "NuGet Dependencies"
Cohesion: 0.22
Nodes (9): DigitalMarketplace, net8.0, Microsoft.AspNetCore.Identity.EntityFrameworkCore (8.0.*), Microsoft.AspNetCore.Identity.UI (8.0.*), Microsoft.EntityFrameworkCore.Design (8.0.*), Microsoft.EntityFrameworkCore.Tools (8.0.*), Microsoft.VisualStudio.Web.CodeGeneration.Design (8.0.0), Npgsql.EntityFrameworkCore.PostgreSQL (8.0.*) (+1 more)

### Community 13 - "PurchaseService Implementation"
Cohesion: 0.36
Nodes (4): Guid, IEnumerable, Task, PurchaseService

### Community 14 - "Home Controller"
Cohesion: 0.38
Nodes (4): Controller, IActionResult, HomeController, ResponseCache

### Community 15 - "LocalFileService"
Cohesion: 0.33
Nodes (4): IWebHostEnvironment, IFormFile, Task, LocalFileService

### Community 16 - "CloudFileService"
Cohesion: 0.40
Nodes (3): IFormFile, Task, CloudFileService

### Community 17 - "Identity ViewImports"
Cohesion: 0.50
Nodes (3): Microsoft.AspNetCore.Identity, DigitalMarketplace.Areas.Identity, DigitalMarketplace.Areas.Identity.Pages

### Community 19 - "JS Library Licenses"
Cohesion: 1.00
Nodes (3): MIT License — jQuery (OpenJS Foundation), MIT License — jQuery Validation (Jörn Zaefferer), MIT License — jQuery Validation Unobtrusive (.NET Foundation)

## Knowledge Gaps
- **51 isolated node(s):** `LoginModel`, `InputModel`, `RegisterModel`, `InputModel`, `DigitalMarketplace.Areas.Identity.Pages.Account` (+46 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **9 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `DigitalMarketplace.Services` connect `Controller & Data Core` to `Identity Register Flow`, `Checkout Payment Flow`, `Product Model & IProductService`, `Products Controller CRUD`, `Identity Login Flow`, `LocalFileService`, `CloudFileService`?**
  _High betweenness centrality (0.160) - this node is a cross-community bridge._
- **Why does `DigitalMarketplace.Data` connect `Controller & Data Core` to `EF Core Migrations`?**
  _High betweenness centrality (0.131) - this node is a cross-community bridge._
- **Why does `Product` connect `Product Model & IProductService` to `Identity Register Flow`, `Controller & Data Core`, `Products Controller CRUD`, `Purchases Controller`, `Purchase Model & AamarPay`, `PurchaseService Implementation`?**
  _High betweenness centrality (0.098) - this node is a cross-community bridge._
- **What connects `LoginModel`, `InputModel`, `RegisterModel` to the rest of the system?**
  _51 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `EF Core Migrations` be split into smaller, more focused modules?**
  _Cohesion score 0.0677361853832442 - nodes in this community are weakly interconnected._
- **Should `Identity Register Flow` be split into smaller, more focused modules?**
  _Cohesion score 0.07956989247311828 - nodes in this community are weakly interconnected._
- **Should `Controller & Data Core` be split into smaller, more focused modules?**
  _Cohesion score 0.12 - nodes in this community are weakly interconnected._