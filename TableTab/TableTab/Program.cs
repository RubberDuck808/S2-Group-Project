using TableTab.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;
using System;
using TableTab.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSignalR();

builder.Services.AddScoped<DBHelper>();
builder.Services.AddScoped<TableTab.AccountQuery.AccountQueryDB>();
builder.Services.AddScoped<TableTab.Services.RegisterService>();
builder.Services.AddScoped<TableTab.Services.LoginService>();
builder.Services.AddScoped<TableTab.Services.AccountService>();
builder.Services.AddScoped<TableTab.Services.OrderHubService>();

builder.Services.AddDistributedMemoryCache();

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

app.UseAuthorization();

app.MapRazorPages();
app.MapHub<TableTab.Services.OrderHubService>("/orderHub");

app.MapFallbackToPage("/ManualCode");

app.Run();