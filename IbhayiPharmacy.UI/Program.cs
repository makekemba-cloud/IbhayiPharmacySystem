using IbhayiPharmacy.Data.DataAccess;
using IbhayiPharmacy.Data.Repository;
using IbhayiPharmacy.Data.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using QuestPDF.Infrastructure;
using System.Globalization;

System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
QuestPDF.Settings.License = LicenseType.Community;
// 🔹 Add Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Home/Login";        // Redirect if not logged in
        options.AccessDeniedPath = "/Home/Error"; // Redirect if unauthorized
    });

// 🔹 Add session support
builder.Services.AddDistributedMemoryCache(); // Required for session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true; // GDPR compliance
});

var connectionString = builder.Configuration.GetConnectionString("conn");

// 🔹 Register repositories and services
builder.Services.AddTransient<ISqlDataAccess, SqlDataAccess>();
builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddTransient<IWalkInDispenseRepository, WalkInDispenseRepository>();
builder.Services.AddTransient<IDoctorRepository, DoctorRepository>();
builder.Services.AddTransient<IActiveIngredientRepository, ActiveIngredientRepository>();
builder.Services.AddTransient<IDosageFormRepository, DosageFormRepository>();
builder.Services.AddTransient<ISupplierRepository, SupplierRepository>();
builder.Services.AddTransient<IMedicationRepository, MedicationRepository>();
builder.Services.AddTransient<IPharmacyDetailsRepository, PharmacyDetailsRepository>();
builder.Services.AddTransient<IPharmacistsRepository, PharmacistsRepository>();
builder.Services.AddTransient<IPharmacistRepository, PharmacistRepository>();
builder.Services.AddTransient<IStockLevelRepository, StockLevelRepository>();
builder.Services.AddTransient<IPharmacyManagerRepository, PharmacyManagerRepository>();
builder.Services.AddTransient<ICustomerRepository, CustomerRepository>();
builder.Services.AddTransient<IDispensePrescriptionRepository, DispensePrescriptionRepository>();
builder.Services.AddTransient<IPrescriptionRepository, PrescriptionRepository>();
builder.Services.AddTransient<IUnprocessedPrescriptionRepository, UnprocessedPrescriptionRepository>();
builder.Services.AddTransient<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ISmsService, SmsService>();


var cultureInfo = new CultureInfo("en-ZA");
CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts(); // Default HSTS value is 30 days
}
app.Use(async (context, next) =>
{
    // Set no-cache headers for all responses
    context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
    context.Response.Headers["Pragma"] = "no-cache";
    context.Response.Headers["Expires"] = "0";
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";

    await next();
});
// Optional: Specific cache control for authenticated areas
app.UseWhen(context =>
    context.Request.Path.StartsWithSegments("/Pharmacist") ||
    context.Request.Path.StartsWithSegments("/Dispense") ||
    context.Request.Path.StartsWithSegments("/Admin"),
    appBuilder =>
    {
        appBuilder.Use(async (context, next) =>
        {
            context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate, max-age=0";
            context.Response.Headers["Pragma"] = "no-cache";
            context.Response.Headers["Expires"] = "0";
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            await next();
        });
    });
app.UseDeveloperExceptionPage();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Optionally, enforce it per request too:
var supportedCultures = new[] { cultureInfo };
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-ZA"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});
// 🔹 Add session middleware BEFORE authentication/authorization
app.UseSession();

// 🔹 Order matters: UseAuthentication MUST come before UseAuthorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");




app.Run();
