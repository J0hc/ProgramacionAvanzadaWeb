using QuestPDF.Infrastructure;
using Microsoft.AspNetCore.Authentication.Cookies;
using SistemaClinica.MVC.Services;
using SistemaClinica.MVC.Services;

var builder = WebApplication.CreateBuilder(args);

// ========================================
// MVC
// ========================================

builder.Services.AddControllersWithViews();

// ========================================
// HTTP CLIENT - API
// ========================================

builder.Services.AddHttpContextAccessor();

builder.Services.AddTransient<JwtAuthorizationHandler>();

builder.Services.AddHttpClient("SistemaClinicaAPI", client =>
{
    var baseUrl = builder.Configuration["ApiSettings:BaseUrl"];

    client.BaseAddress = new Uri(baseUrl!);
})
.AddHttpMessageHandler<JwtAuthorizationHandler>();

// ========================================
// SERVICES
// ========================================

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<PatientService>();
builder.Services.AddScoped<DoctorService>();
builder.Services.AddScoped<AppointmentService>();
builder.Services.AddScoped<PdfService>();
// ========================================
// AUTENTICACIÓN POR COOKIE
// ========================================

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";

        options.AccessDeniedPath = "/Account/AccessDenied";

        options.ExpireTimeSpan = TimeSpan.FromHours(2);

        options.SlidingExpiration = true;
    });

// ========================================
// AUTORIZACIÓN
// ========================================

builder.Services.AddAuthorization();

QuestPDF.Settings.License =
    LicenseType.Community;

var app = builder.Build();

// ========================================
// MIDDLEWARE
// ========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

// ========================================
// AUTHENTICATION
// ========================================

app.UseAuthentication();

// ========================================
// AUTHORIZATION
// ========================================

app.UseAuthorization();

// ========================================
// ROUTING
// ========================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Admin}/{action=Dashboard}/{id?}");

app.Run();