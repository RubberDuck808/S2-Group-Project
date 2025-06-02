using TableTab.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http; // Needed for CookieBuilder options
using System;
using Stripe;
using Services;
using Models;
using MSSQL;
using TableTab.Services;
using Microsoft.AspNetCore.Authentication.Cookies; // Needed for TimeSpan

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSignalR();

builder.Services.AddScoped<DBHelper>();
builder.Services.AddScoped<TableTab.AccountQuery.AccountQueryDB>();
builder.Services.AddScoped<IngredientQueryDB>();
builder.Services.AddScoped<RegisterService>();
builder.Services.AddScoped<LoginService>();
builder.Services.AddScoped<TableTab.Services.AccountService>();
builder.Services.AddScoped<RestaurantService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<TableTab.Interfaces.IPaymentService, StripePaymentService>();
builder.Services.AddScoped<RestaurantDB>();
builder.Services.AddScoped<IngredientService>();
builder.Services.AddScoped<MSSQL.IngredientManipulationQueries>();
// *** 1. Configure Session State Services ***
// Add a distributed cache service to store session data.
// AddDistributedMemoryCache is the simplest option for single-server apps.
// For multi-server or scalable scenarios, consider Redis or SQL Server cache.
builder.Services.AddScoped<TableTab.Services.IngredientService>();
builder.Services.AddScoped<TableTab.Services.OrderHubService>();
builder.Services.AddScoped<CategoryItemQueryDb>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    string connectionString = configuration.GetConnectionString("DefaultConnection");
    return new CategoryItemQueryDb(connectionString);
});
builder.Services.AddScoped<CategoriesServices>();


builder.Services.AddDistributedMemoryCache();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login"; 
        options.LogoutPath = "/Logout"; 
        options.AccessDeniedPath = "/AccessDenied"; 
        options.ExpireTimeSpan = TimeSpan.FromDays(1); 
        options.SlidingExpiration = true;
    });

builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<ManageMenuDB>();
builder.Services.AddScoped<MenuItemService>();
builder.Services.AddScoped<ImageFileService>();
builder.Services.AddScoped<WhitelabelService>();


StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];

// Add the session service and configure its options.
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".TableTab.Session";
});

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
// *** End Enable Session Middleware ***
app.UseAuthentication();
app.UseAuthorization(); // Authorization might depend on session state

app.MapRazorPages();
app.MapHub<TableTab.Services.OrderHubService>("/orderHub");

app.UseDeveloperExceptionPage();

app.MapFallbackToPage("/ManualCode");

app.Run();