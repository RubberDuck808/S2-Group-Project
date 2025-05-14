using TableTab.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http; // Needed for CookieBuilder options
using System;
using MSSQL;
using TableTab.Services;
using Microsoft.AspNetCore.Authentication.Cookies; // Needed for TimeSpan

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSignalR();

builder.Services.AddScoped<DBHelper>();
builder.Services.AddScoped<TableTab.AccountQuery.AccountQueryDB>();
builder.Services.AddScoped<MSSQL.IngredientQueryDB>();
builder.Services.AddScoped<TableTab.Services.RegisterService>();
builder.Services.AddScoped<TableTab.Services.LoginService>();
builder.Services.AddScoped<TableTab.Services.AccountService>();
builder.Services.AddScoped<TableTab.Services.IngredientService>();
builder.Services.AddScoped<TableTab.Services.OrderHubService>();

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