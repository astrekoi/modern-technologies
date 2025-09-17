using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MvcCreditApp.Data;
using MvcCreditApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var defaultConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Конфигурация ApplicationDbContext для Identity с SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(defaultConnectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Конфигурация CreditContext с SQLite
var creditConnectionString = builder.Configuration.GetConnectionString("CreditContext")
    ?? throw new InvalidOperationException("Connection string 'CreditContext' not found.");

builder.Services.AddDbContext<CreditContext>(options =>
    options.UseSqlite(creditConnectionString));

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Инициализация и создание баз данных
using (var scope = app.Services.CreateScope())
{
  var services = scope.ServiceProvider;

  try
  {
    // Обеспечиваем создание базы данных Identity
    var identityContext = services.GetRequiredService<ApplicationDbContext>();
    identityContext.Database.EnsureCreated();

    // Обеспечиваем создание базы данных Credit и заполнение начальными данными
    var creditContext = services.GetRequiredService<CreditContext>();
    creditContext.Database.EnsureCreated();

    SeedData.Initialize(services);
  }
  catch (Exception ex)
  {
    // Логируем ошибку, если что-то пошло не так
    var logger = services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "Произошла ошибка при создании баз данных.");
  }
}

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
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
