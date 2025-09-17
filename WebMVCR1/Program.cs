using Microsoft.EntityFrameworkCore;
using WebMVCR1.Models;

var builder = WebApplication.CreateBuilder(args);

// Добавляем сервисы для MVC
builder.Services.AddControllersWithViews();

// Добавляем Entity Framework для демонстрации работы с базой данных
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Регистрируем репозитории
builder.Services.AddSingleton<PersonRepository>();

var app = builder.Build();

// Настройка конвейера обработки запросов
if (!app.Environment.IsDevelopment())
{
  app.UseExceptionHandler("/Home/Error");
  app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// Настройка маршрутизации
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Дополнительные маршруты для упражнений
app.MapControllerRoute(
    name: "exercise",
    pattern: "Exercise/{action=Index}",
    defaults: new { controller = "Exercise" });

app.Run();
