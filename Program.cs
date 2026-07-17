using DigitalMarketplace.Data;
using DigitalMarketplace.Services;
using DigitalMarketplace.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add AuthService to the container.
builder.Services.AddScoped<IAuthService, AuthService>();
// Add services to the container.

// Register BOTH services as transient (they aren't active yet, just available)
builder.Services.AddTransient<LocalFileService>();
builder.Services.AddTransient<CloudFileService>();

// The Factory Delegate: Decide which one to use at runtime
builder.Services.AddScoped<IFileService>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var storageProvider = configuration["StorageSettings:Provider"];

    if (storageProvider == "Cloud")
    {
        return provider.GetRequiredService<CloudFileService>();
    }

    return provider.GetRequiredService<LocalFileService>();
});

// Register the real payment service (aamarPay)
builder.Services.AddHttpClient<AamarPayPaymentService>();
builder.Services.AddScoped<IPaymentService>(provider =>
    provider.GetRequiredService<AamarPayPaymentService>());

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IPurchaseService, PurchaseService>();
builder.Services.AddControllersWithViews();

// Bind settings sections
builder.Services.Configure<AamarPaySettings>(builder.Configuration.GetSection("AamarPaySettings"));

// Add postgresql DbContext to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add identity to the container.
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>() // <-- Add this line!
    .AddEntityFrameworkStores<ApplicationDbContext>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
