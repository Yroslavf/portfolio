var builder = WebApplication.CreateBuilder(args);

// Добавляем сервисы
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ВОТ СЮДА добавь ↓↓↓
app.UseStaticFiles();   // ✅ эта строка включает доступ к wwwroot

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
