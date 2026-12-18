using System.Globalization;
using CoGdziePlock.Web.Data;
using CoGdziePlock.Web.Infrastructure;
using CoGdziePlock.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Połączenie z bazą danych SQL Server (ciąg połączenia w pliku appsettings.json)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Nie znaleziono ciągu połączenia 'DefaultConnection'.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Użytkownicy i role (ASP.NET Core Identity)
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = false;

        // wymagania dotyczące hasła
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;

        // blokada konta na 15 minut po 5 nieudanych próbach logowania
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddErrorDescriber<PolishIdentityErrorDescriber>();

// Kontrolery i widoki + polskie komunikaty przy błędnych wartościach w formularzach
builder.Services.AddControllersWithViews(options =>
{
    options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(x => "To pole jest wymagane.");
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((value, field) => $"Wartość „{value}” jest niepoprawna.");
    options.ModelBindingMessageProvider.SetValueIsInvalidAccessor(value => $"Wartość „{value}” jest niepoprawna.");
});

var app = builder.Build();

// Utworzenie bazy danych i wypełnienie jej danymi startowymi
await AppSeeder.Initialize(app.Services);

// Polski format dat i liczb (np. 20.12.2026)
var culture = new CultureInfo("pl-PL");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

// Konfiguracja potoku żądań HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Przyjazne strony błędów, np. 404 – nie znaleziono strony
app.UseStatusCodePagesWithReExecute("/Home/StatusCodePage/{0}");

// Nagłówki bezpieczeństwa dodawane do każdej odpowiedzi serwera
app.Use(async (context, next) =>
{
    // przeglądarka może wczytywać skrypty, style i obrazy tylko z naszej strony (ochrona przed XSS)
    context.Response.Headers["Content-Security-Policy"] =
        "default-src 'self'; img-src 'self' data:; style-src 'self'; script-src 'self'; font-src 'self'; frame-ancestors 'none'";
    // strony nie można osadzić w ramce na innej witrynie (ochrona przed clickjackingiem)
    context.Response.Headers["X-Frame-Options"] = "DENY";
    // przeglądarka nie zgaduje typu pliku
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    await next();
});

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
