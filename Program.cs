using Microsoft.EntityFrameworkCore;
using CourseSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// =========== 1. ДОДАЄМО СЕРВІСИ MVC ===========
builder.Services.AddControllersWithViews();

// =========== 2. КОНТЕКСТ БАЗИ ДАНИХ КУРСІВ ===========
builder.Services.AddDbContext<CourseDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("CourseSystemConnection")
    );
});

// =========== 3. КОНТЕКСТ IDENTITY БАЗИ ДАНИХ ===========
builder.Services.AddDbContext<AppIdentityDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("IdentityConnection")
    );
});

// =========== 4. НАЛАШТУВАННЯ IDENTITY ===========
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Налаштування пароля
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 8;

    // Налаштування користувача
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = false;

    // Налаштування входу
    options.SignIn.RequireConfirmedAccount = false;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<AppIdentityDbContext>()
.AddDefaultTokenProviders()
.AddUserStore<UserStore<ApplicationUser, IdentityRole, AppIdentityDbContext, string, IdentityUserClaim<string>,
    IdentityUserRole<string>, IdentityUserLogin<string>, IdentityUserToken<string>, IdentityRoleClaim<string>>>()
.AddRoleStore<RoleStore<IdentityRole, AppIdentityDbContext, string, IdentityUserRole<string>, IdentityRoleClaim<string>>>();

// =========== 5. РЕЄСТРАЦІЯ РЕПОЗИТОРІЇВ ===========
builder.Services.AddScoped<ICourseRepository, EFCourseRepository>();
builder.Services.AddScoped<IInstructorRepository, EFInstructorRepository>();

// =========== 6. РЕЄСТРАЦІЯ VIEW COMPONENTS ===========
builder.Services.AddScoped<CourseSystem.Components.NavigationMenuViewComponent>();
builder.Services.AddScoped<CourseSystem.Components.CartSummaryViewComponent>();

// =========== 7. СЕСІЇ ТА CACHE ===========
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".CourseSystem.Session";
});

// =========== 8. ДОДАТКОВІ СЕРВІСИ ===========
builder.Services.AddHttpContextAccessor();
builder.Services.AddRazorPages(); // Для можливої інтеграції з Identity UI

// =========== 9. НАЛАШТУВАННЯ COOKIES ===========
builder.Services.ConfigureApplicationCookie(options =>
{
    // Шлях до логіну
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";

    // Налаштування cookies
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(30);
    options.SlidingExpiration = true;
});

// =========== 10. ПОБУДОВА ДОДАТКУ ===========
var app = builder.Build();

// =========== 11. НАЛАШТУВАННЯ PIPELINE ===========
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
app.UseStaticFiles();

// =========== 12. СЕСІЇ ===========
app.UseSession();

// =========== 13. АУТЕНТИФІКАЦІЯ ТА АВТОРИЗАЦІЯ ===========
app.UseAuthentication();
app.UseAuthorization();

// =========== 14. МАРШРУТИЗАЦІЯ ===========
app.MapControllerRoute(
    name: "admin",
    pattern: "Admin/{controller=AdminCourse}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages(); // Для Identity UI

// =========== 15. ЗАПОВНЕННЯ ДАНИХ ===========
SeedData.EnsurePopulated(app);

// =========== 16. СТВОРЕННЯ РОЛЕЙ ===========
await SeedRoles.CreateRoles(app.Services);

// =========== 17. ЗАПУСК ДОДАТКУ ===========
app.Run();