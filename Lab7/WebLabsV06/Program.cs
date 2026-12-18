using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebLabsV06.DAL.Data;
using WebLabsV06.DAL.Entities;
using WebLabsV06.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC сохраняет все контроллеры и представления из предыдущей части.
builder.Services.AddControllersWithViews();

// SQL Server LocalDB и ASP.NET Core Identity.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Не задана строка подключения DefaultConnection.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequiredLength = 6;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireDigit = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

builder.Services.AddAuthorization();
builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// При наличии LocalDB миграция и начальное заполнение выполняются автоматически.
// Если LocalDB ещё не установлен, сайт всё равно запускается, а ошибка видна в консоли.
Exception? databaseInitializationError = null;
for (var attempt = 1; attempt <= 3; attempt++)
{
    try
    {
        await DbInitializer.InitializeAsync(app.Services);
        databaseInitializationError = null;
        break;
    }
    catch (Exception exception)
    {
        databaseInitializationError = exception;
        if (attempt < 3)
        {
            app.Logger.LogWarning(exception,
                "Попытка подключения к LocalDB {Attempt} не удалась. Повтор через 2 секунды.", attempt);
            await Task.Delay(TimeSpan.FromSeconds(2));
        }
    }
}

if (databaseInitializationError is not null)
{
    app.Logger.LogError(databaseInitializationError,
        "Не удалось подключиться к SQL Server LocalDB или выполнить миграции. " +
        "Установите SQL Server Express LocalDB и повторно запустите приложение.");
}

// Явные короткие маршруты каталога: /Product и /Product/Index.
app.MapControllerRoute(
    name: "product-short",
    pattern: "Product",
    defaults: new { controller = "Product", action = "Index" });

app.MapControllerRoute(
    name: "product-actions",
    pattern: "Product/{action=Index}/{id?}",
    defaults: new { controller = "Product" });

// Явные короткие маршруты корзины: /Cart и /Cart/Index.
app.MapControllerRoute(
    name: "cart-short",
    pattern: "Cart",
    defaults: new { controller = "Cart", action = "Index" });

app.MapControllerRoute(
    name: "cart-actions",
    pattern: "Cart/{action=Index}/{id?}",
    defaults: new { controller = "Cart" });

// Маршруты MVC для областей и обычных контроллеров.
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Razor Pages обслуживают Admin и страницы Identity.
app.MapRazorPages();

app.Run();
