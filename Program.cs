using Microsoft.EntityFrameworkCore;
using ToolCaptureAppClean_R2.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// SQLite path (works on Windows + Render)
var root = Directory.GetCurrentDirectory();
var dbPath = Path.Combine(root, "AppData");
Directory.CreateDirectory(dbPath);

var conn = $"Data Source={Path.Combine(dbPath, "toolcapture.db")}";
builder.Services.AddDbContext<AppDbContext>(opts =>
    opts.UseSqlite(conn));

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=ToolTests}/{action=Index}/{id?}");

// Render requirement
app.Urls.Add("http://0.0.0.0:5000");

app.Run();
