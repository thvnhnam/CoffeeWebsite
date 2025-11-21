using CoffeeWebsite.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// --- Cấu hình Database ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// --- Cấu hình Session ---
builder.Services.AddSession();

// --- Cấu hình MVC ---
builder.Services.AddControllersWithViews();

// --- Sử dụng Cookie Authentication (thay cho JWT) ---
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";          // nếu chưa đăng nhập sẽ tự chuyển đến Login
        options.LogoutPath = "/Account/Logout";        // trang logout
        options.AccessDeniedPath = "/Account/Login";   // khi bị cấm truy cập
        options.ExpireTimeSpan = TimeSpan.FromDays(7); // thời hạn cookie
    });

// --- Đăng ký dịch vụ khác ---
builder.Services.AddScoped<CoffeeWebsite.Services.JwtService>(); // nếu vẫn dùng để tạo token nội bộ

var app = builder.Build();

// --- Middleware ---
app.UseStaticFiles();
app.UseSession();

app.UseRouting();

app.UseAuthentication();  // dùng cookie login
app.UseAuthorization();

// --- Cấu hình route mặc định ---
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
