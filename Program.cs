using Microsoft.EntityFrameworkCore;
using SmartHIS.Data;

var builder = WebApplication.CreateBuilder(args);

// Replit exposes the app through the port below. Bind to 0.0.0.0 so the webview can reach it.
var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

builder.Services.AddControllersWithViews();

// Connection settings come from Replit Secrets / environment variables, never from source code.
// See Data/DatabaseConfig.cs for the order in which variables are read.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(DatabaseConfig.BuildConnectionString()));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
