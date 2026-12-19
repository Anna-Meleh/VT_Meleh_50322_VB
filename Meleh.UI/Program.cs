using Meleh.UI.Middleware;
using Serilog;
using Meleh.UI.Data;
using Meleh.UI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("SqLiteConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
    options.Password.RequireDigit = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
})
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddAuthorization(opt =>
{
    opt.AddPolicy("admin", p =>
    p.RequireClaim(ClaimTypes.Role, "admin"));
});

builder.Services.AddTransient<IEmailSender, NoOpEmailSender>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(options =>
    options.Conventions.AuthorizeAreaFolder("Admin", "/", "admin"));
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File(builder.Configuration["FileLogging:Path"]
        ?? Path.Combine(builder.Environment.ContentRootPath, "logs", "log.txt"),
        rollingInterval: RollingInterval.Day)
    .CreateLogger();
builder.Services.AddSingleton<Serilog.ILogger>(Log.Logger);
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7002/";
builder.Services.AddHttpClient<IProductService, ApiProductService>(options =>
{
    options.BaseAddress = new Uri(new Uri(apiBaseUrl), "api/buildings/");
});
builder.Services.AddHttpClient<ICategoryService, ApiCategoryService>(options =>
{
    options.BaseAddress = new Uri(new Uri(apiBaseUrl), "api/categories/");
});

var app = builder.Build();
app.Lifetime.ApplicationStopped.Register(Log.CloseAndFlush);
// Внешний middleware видит редиректы HTTPS/авторизации, ошибки и ответы статических файлов.
app.UseFileLogger();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();


app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

await DbInitializer.SetupAdmin(app);




app.Run();
