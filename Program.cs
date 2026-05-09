using Microsoft.EntityFrameworkCore;
using StudentTask02.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. إضافة خدمة قاعدة البيانات
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. إضافة خدمات الـ MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 3. إعدادات الـ Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// 4. إعداد الطريق الافتراضي (Routing)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();