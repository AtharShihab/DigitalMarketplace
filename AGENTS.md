# DigitalMarketplace — Project Guidelines

## Architecture

- **ASP.NET Core 8.0** MVC web app with PostgreSQL (Npgsql) and ASP.NET Core Identity.
- **Layer flow**: Controllers → Services (interfaces + implementations) → EF Core DbContext → PostgreSQL.
- **Identity**: `ApplicationDbContext` inherits from `IdentityDbContext<IdentityUser>`. Roles ("Seller") are assigned via `IAuthService/AuthService`.
- **Two strategy/factory patterns** used in DI (see `Program.cs`):
  - `IFileService` → resolves `LocalFileService` or `CloudFileService` based on `StorageSettings:Provider` config.
  - `IPaymentService` → currently resolves `MockPaymentService` (placeholder for real gateway like SSLCommerz).
- **Payment flow**: User clicks "Buy Now" → POST `/Checkout/Buy` → Purchase created (Pending) → redirect to gateway → gateway POSTs to `/Checkout/Callback` → Purchase updated (Completed/Failed).

## Build & Run

```bash
# Build
dotnet build

# Run (HTTP)
dotnet run --launch-profile http

# Run (HTTPS)
dotnet run --launch-profile https
```

- Dev server runs on `http://localhost:5179` or `https://localhost:7245`.
- Database: PostgreSQL on `localhost:5432`, database `MarketplaceDb`.

## Code Style

- **Nullable enabled**, ImplicitUsings enabled (`.csproj`).
- All service methods and controller actions are `async Task`/`async Task<T>`.
- Interface-based DI: every service has an `I*` interface.
- Naming: PascalCase for classes/methods, camelCase for parameters, `I` prefix for interfaces.
- Namespaces: `DigitalMarketplace.Controllers`, `DigitalMarketplace.Services`, `DigitalMarketplace.Models`, `DigitalMarketplace.Data`.
- Views use Razor with Bootstrap 5, Tag Helpers (`asp-*`), and `ViewData["Title"]` for page titles.

## Conventions & Patterns

### Controllers
- `[Authorize]` at class level for protected controllers (`CheckoutController`, `PurchasesController`).
- `[Authorize(Roles = "Seller")]` on individual actions for seller-only operations.
- Ownership verification: compare `SellerId` with current user ID server-side, return `Forbid()` on mismatch.
- `[ValidateAntiForgeryToken]` on all POST actions.
- `ModelState.Remove()` for server-set fields like `SellerId` and `FileUrl`.

### Services
- **`ProductService`**: Full CRUD. `CreateProductAsync` sets `Id = Guid.NewGuid()` and `CreatedDate = DateTime.UtcNow`. `UpdateProductAsync` does property-by-property copy (Title, Description, Price, FileUrl). Throws `KeyNotFoundException` if not found.
- **`PurchaseService`**: `HasUserPurchasedProductAsync` checks `PaymentStatus == "Completed"`. `GetUserPurchasesAsync` uses two-step query.
- **`AuthService`**: Creates role if it doesn't exist, then assigns user.
- **`LocalFileService`**: Uploads to `wwwroot/uploads/` with GUID-prefixed filenames. `DeleteFileAsync` is a no-op.
- **`MockPaymentService`**: `InitiatePaymentAsync` returns URL to local `/Checkout/MockGateway`. `ValidatePaymentAsync` checks `callbackData["status"] == "SUCCESS"`.

### Data
- Domain models (`Product`, `Purchase`) have data annotations (`[Key]`, `[Required]`, `[ForeignKey]`). EF Core conventions + annotations — no `OnModelCreating` overrides in `ApplicationDbContext`.
- `CheckoutController` injects `ApplicationDbContext` directly (exceptions to the service pattern exist).

### Known Technical Debt
- `ViewModels/` folder exists but is empty — views bind directly to domain models.
- `PricePaid` on `Purchase` is never assigned in code.
- `StripeSessionId` is a placeholder (empty string default).
- `DeleteFileAsync` is a no-op in both file service implementations.
- No logging (`ILogger<T>`) used anywhere.
- No pagination on product listing.
- No unit tests.
- `ViewPdf` in `PurchasesController` hardcodes local file path — will break with cloud storage.
