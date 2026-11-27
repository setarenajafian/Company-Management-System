using System.Globalization;
using CompanyDB.Web.Data;
using CompanyDB.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<CompanyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CompanyDb")));
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/");
    options.Conventions.AllowAnonymousToPage("/Account/Login");
    options.Conventions.AuthorizeFolder("/Employees", "EmployeeAccess");
    options.Conventions.AuthorizeFolder("/Projects", "EmployeeAccess");
    options.Conventions.AuthorizeFolder("/Attendance", "EmployeeAccess");
    options.Conventions.AuthorizeFolder("/Payroll", "FinanceAccess");
    options.Conventions.AuthorizeFolder("/Invoices", "FinanceAccess");
    options.Conventions.AuthorizeFolder("/Reports", "ReportAccess");
});
builder.Services.AddScoped<ProcedureService>();
builder.Services.AddScoped<ReportService>();
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Denied";
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("EmployeeAccess", policy => policy.RequireRole("Admin", "HR"));
    options.AddPolicy("FinanceAccess", policy => policy.RequireRole("Admin", "Finance"));
    options.AddPolicy("ReportAccess", policy => policy.RequireRole("Admin", "Reports"));
});

var persianCulture = new CultureInfo("fa-IR");
persianCulture.DateTimeFormat.Calendar = new GregorianCalendar();
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(persianCulture),
    SupportedCultures = [persianCulture],
    SupportedUICultures = [persianCulture]
};

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRequestLocalization(localizationOptions);

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
