using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using PersonalResearchAssistantV5.Data;
using PersonalResearchAssistantV5.Models;
using PersonalResearchAssistantV5.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "ConnectionStrings:DefaultConnection is not configured. See README.md for local setup instructions.");

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

if (string.Equals(builder.Configuration["Database:Provider"], "PostgreSQL", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddDbContext<ApplicationDbContext, PostgresApplicationDbContext>(options =>
        options.UseNpgsql(connectionString));
    builder.Services.AddDataProtection().SetApplicationName("ResearchAtlas")
        .PersistKeysToDbContext<ApplicationDbContext>();
}
else
{
    builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseMySQL(connectionString));
}

var port = builder.Configuration["PORT"];
if (int.TryParse(port, out var listenPort) && listenPort is > 0 and <= 65535)
    builder.WebHost.UseUrls($"http://0.0.0.0:{listenPort}");

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = builder.Configuration.GetValue<bool>("Hosting:ProxyTerminatesHttps")
        ? CookieSecurePolicy.Always
        : CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

builder.Services.AddScoped<ApplicationDataSeeder>();
builder.Services.AddSingleton<IPdfStorageService, PdfStorageService>();
builder.Services.AddSingleton<IPdfAnalysisService, PdfAnalysisService>();
builder.Services.AddSingleton<PaperIngestionGate>();
builder.Services.AddScoped<ResearchLibrary>();

var app = builder.Build();

// Enable only on a deployment whose ingress proxy owns the public HTTPS endpoint.
if (builder.Configuration.GetValue<bool>("Hosting:ProxyTerminatesHttps"))
{
    app.Use((context, next) =>
    {
        context.Request.Scheme = "https";
        return next();
    });
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

var demoRoot = Path.Combine(app.Environment.ContentRootPath, "docs");
if (Directory.Exists(demoRoot))
{
    var demoFileProvider = new PhysicalFileProvider(demoRoot);
    app.UseDefaultFiles(new DefaultFilesOptions
    {
        FileProvider = demoFileProvider,
        RequestPath = "/demo"
    });
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = demoFileProvider,
        RequestPath = "/demo"
    });
}

app.UseWhen(
    context => !context.Request.Path.Value!.Replace('\\', '/').Split('/')
        .Any(segment => string.Equals(segment.TrimEnd('.', ' '), "uploads", StringComparison.OrdinalIgnoreCase)),
    branch => branch.UseStaticFiles());
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/healthz", () => Results.Ok("ok")).AllowAnonymous();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<ApplicationDataSeeder>();
    await seeder.InitializeAsync();
}

app.Run();

public partial class Program;
