using Inzynierka;
using Inzynierka.Data;
using Inzynierka.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Inzynierka.Services;
using System.Globalization;
using Microsoft.AspNetCore.Localization;

// Ominięcie limitu inotify (128 instancji) w środowisku Linux na Renderze
Environment.SetEnvironmentVariable("DOTNET_USE_POLLING_FILE_WATCHER", "1");

var builder = WebApplication.CreateBuilder(args);

// 1. Połączenie z bazą danych (obsługa zmiennej środowiskowej z Rendera lub appsettings lokalnie)
var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                       ?? builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// 2. Poprawna, JEDNORAZOWA konfiguracja Identity z włączonym wymogiem potwierdzenia maila
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true; // Wymaga potwierdzenia e-mail


})
.AddRoles<IdentityRole>()
.AddErrorDescriber<PolishIdentityErrorDescriber>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// 3. Rejestracja serwisu wysyłającego maile
builder.Services.AddTransient<IEmailSender, EmailSender>();

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var culture = new CultureInfo("pl-PL");

    options.DefaultRequestCulture = new RequestCulture(culture);
    options.SupportedCultures = new[] { culture };
    options.SupportedUICultures = new[] { culture };
});

var app = builder.Build();

app.UseRequestLocalization();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    /*
    try
    {
        await Inzynierka.DataSeed.DataSeeder.InitializeAsync(services);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Wystąpił błąd podczas seedowania bazy: {ex.Message}");
    }
    */
}

// Configure the HTTP request pipeline.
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

app.UseAuthentication(); // Bardzo ważne przy pracy z Identity!
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

// 4. Inicjalizacja ról i konta Administratora
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.Migrate();

    string[] roleNames = { "Admin", "User" };
    foreach (var roleName in roleNames)
    {
        var roleExist = await roleManager.RoleExistsAsync(roleName);
        if (!roleExist)
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    var poweruser = await userManager.FindByEmailAsync("damian.pakosinski@gmail.com");
    if (poweruser != null && !await userManager.IsInRoleAsync(poweruser, "Admin"))
    {
        await userManager.AddToRoleAsync(poweruser, "Admin");
    }
}

app.Run();