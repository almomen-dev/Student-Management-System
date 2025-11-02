using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using StudentManagement.BLL.Services;
using StudentManagement.DAL;
using StudentManagement.DAL.Repository;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------------------------------
// 1️⃣ Configure Database Context
// ----------------------------------------------------
builder.Services.AddDbContext<StudentManagementDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// ----------------------------------------------------
// 2️⃣ Register Application Services (Dependency Injection)
// ----------------------------------------------------
builder.Services.AddScoped<StudentRepository>();
builder.Services.AddScoped<StudentServices>();

// ----------------------------------------------------
// 3️⃣ Add Authentication and Authorization Services
// ----------------------------------------------------
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";      // Redirect if not logged in
        options.AccessDeniedPath = "/Account/AccessDenied"; // Redirect if no permission
    });

builder.Services.AddAuthorization();

// ----------------------------------------------------
// 4️⃣ Add Controllers with Views
// ----------------------------------------------------
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ----------------------------------------------------
// 5️⃣ Configure the HTTP Request Pipeline
// ----------------------------------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ⚠️ Authentication must come BEFORE Authorization
app.UseAuthentication();
app.UseAuthorization();

// ----------------------------------------------------
// 6️⃣ Configure Default Route
// ----------------------------------------------------
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
