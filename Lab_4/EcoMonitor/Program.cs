using EcoMonitor.Core1.Interfaces;
using System.Threading.RateLimiting;
using System.Security.Claims;
using EcoMonitor.Core1.Repositories;
using EcoMonitor.Core1.Data;
using EcoMonitor.Core1.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EcoMonitor.Models.Configurations;

var builder = WebApplication.CreateBuilder(args);

// Configuration
builder.Configuration.Sources.Clear();

builder.Configuration
    .SetBasePath(builder.Environment.ContentRootPath)
    .AddJsonFile("sharedsettings.json")
    .AddJsonFile("appsettings.json")
    .AddJsonFile(
        $"appsettings.{builder.Environment.EnvironmentName}.json",
        optional: true);

if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}

builder.Configuration.AddEnvironmentVariables();
builder.Configuration.AddCommandLine(args);

// Singleton
var configuration = builder.Configuration
    .Get<EcoMonitorConfiguration>()
    ?? throw new InvalidOperationException(
        "Configuration not found.");

builder.Services.AddSingleton(configuration);

// Database
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Identity
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
    options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Repository
builder.Services.AddScoped<IEcoMonitorRepository,
    EcoMonitorSqlServerRepository>();

builder.Services.AddControllersWithViews();

// Rate Limiting
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;

    options.GlobalLimiter =
        PartitionedRateLimiter.Create<HttpContext, string>(context =>
        {
            bool isAuthenticated =
                context.User.Identity?.IsAuthenticated == true;

            string key = isAuthenticated
                ? "user:" + (context.User.FindFirstValue(
                    ClaimTypes.NameIdentifier) ?? context.User.Identity?.Name)
                : "ip:" + context.Connection.RemoteIpAddress;

            return RateLimitPartition.GetFixedWindowLimiter(
                key,
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = isAuthenticated ? 100 : 30,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                    AutoReplenishment = true
                });
        });
});

// Build
var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
    .WithStaticAssets();

app.Run();