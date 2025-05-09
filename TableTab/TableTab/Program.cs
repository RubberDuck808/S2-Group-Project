using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;
using System;
using TableTab;
using MSSQL;
using TableTab.Data; // Make sure this using directive is present for DBHelper

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSignalR();

// Register your MSSQL.OrderHelper for OrderHub
builder.Services.AddScoped<MSSQL.OrderHelper>();

// === ADD THIS LINE BACK IN ===
// Register DBHelper if other parts of your application (like IndexModel) need it.
builder.Services.AddScoped<TableTab.Data.DBHelper>();
// =============================

// *** Session State Services ***
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".TableTab.Session";
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapHub<OrderHub>("/orderHub");
app.MapRazorPages();
app.MapFallbackToPage("/ManualCode");

app.Run();