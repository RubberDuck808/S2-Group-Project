using TableTab.Data;
// Required namespaces for session configuration
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http; // Needed for CookieBuilder options
using System;
using MSSQL;
using TableTab.Services;
using Microsoft.AspNetCore.Authentication.Cookies; // Needed for TimeSpan

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddScoped<DBHelper>();
builder.Services.AddScoped<TableTab.AccountQuery.AccountQueryDB>();
builder.Services.AddScoped<MSSQL.IngredientQueryDB>();
builder.Services.AddScoped<TableTab.Services.RegisterService>();
builder.Services.AddScoped<TableTab.Services.LoginService>();
builder.Services.AddScoped<TableTab.Services.AccountService>();
builder.Services.AddScoped<TableTab.Services.IngredientService>();
// *** 1. Configure Session State Services ***
// Add a distributed cache service to store session data.
// AddDistributedMemoryCache is the simplest option for single-server apps.
// For multi-server or scalable scenarios, consider Redis or SQL Server cache.
builder.Services.AddDistributedMemoryCache();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login"; 
        options.LogoutPath = "/Logout"; 
        options.AccessDeniedPath = "/AccessDenied"; 
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60); 
        options.SlidingExpiration = true;
    });


builder.Services.AddScoped<ManageMenuDB>();
builder.Services.AddScoped<MenuItemService>();
builder.Services.AddScoped<ImageFileService>();

// Add the session service and configure its options.
builder.Services.AddSession(options =>
{
    // Set how long a session can be idle before it's abandoned.
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Adjust as needed

    // Configure the session cookie.
    options.Cookie.HttpOnly = true; // Prevent client-side script access
    options.Cookie.IsEssential = true; // Mark the cookie as essential for GDPR compliance features
    // options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Recommended for HTTPS-only sites
    // options.Cookie.SameSite = SameSiteMode.Strict; // Helps prevent CSRF attacks
    options.Cookie.Name = ".TableTab.Session"; // Optional: Give your session cookie a unique name
});
// *** End Session State Service Configuration ***


var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting(); // Routing must come before session and authorization

// *** 2. Enable Session Middleware ***
// IMPORTANT: Call UseSession() AFTER UseRouting() and BEFORE UseAuthorization() and MapRazorPages().
// This makes session data available to the subsequent middleware components.
app.UseSession();
// *** End Enable Session Middleware ***
app.UseAuthentication();
app.UseAuthorization(); // Authorization might depend on session state

app.MapRazorPages(); // Maps endpoints for Razor Pages

app.MapFallbackToPage("/ManualCode");

app.Run();