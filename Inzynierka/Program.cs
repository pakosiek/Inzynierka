using Inzynierka;
using Inzynierka.Data;
using Inzynierka.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Inzynierka.Services;
using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Authentication;

// Na Renderze włączamy odpytywanie plików, żeby nie przekroczyć limitu inotify.
Environment.SetEnvironmentVariable("DOTNET_USE_POLLING_FILE_WATCHER", "1");

var builder = WebApplication.CreateBuilder(args);

// Pobierz connection string ze środowiska lub z konfiguracji lokalnej.
var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                       ?? builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Konfiguracja logowania i kont użytkowników.
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true; // Konto musi mieć potwierdzony adres e-mail.


})
.AddRoles<IdentityRole>()
.AddErrorDescriber<PolishIdentityErrorDescriber>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Rejestracja usługi wysyłającej wiadomości e-mail.
builder.Services.AddTransient<IEmailSender, EmailSender>();
builder.Services.AddSingleton<MagazynZdjecCloudinary>();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IndeksWyszukiwaniaPostaci>();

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

// Konfiguracja obsługi żądań HTTP.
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
// Pliki dodane podczas pracy aplikacji nie są ujęte w manifeście zasobów kompilacji.
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication(); // Uwierzytelnianie musi być uruchomione przed autoryzacją.
app.Use(async (context, next) =>
{
    var path = context.Request.Path;
    var isStaticAsset = path.StartsWithSegments("/lib")
        || path.StartsWithSegments("/css")
        || path.StartsWithSegments("/js")
        || path.StartsWithSegments("/images")
        || path.StartsWithSegments("/favicon.ico");

    if (!isStaticAsset && context.User.Identity?.IsAuthenticated == true)
    {
        var userManager = context.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.GetUserAsync(context.User);
        if (user?.CzyZablokowany == true)
        {
            await context.SignOutAsync(IdentityConstants.ApplicationScheme);
            context.Response.Redirect("/Identity/Account/Login?zablokowane=true");
            return;
        }
    }

    await next();
});
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

// Utwórz wymagane role i przypisz rolę administratora wskazanemu kontu.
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
