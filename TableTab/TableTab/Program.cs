using TableTab.Data;
using TableTab;
using MSSQL;
using Serilog;
using Serilog.Sinks.File;


Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .WriteTo.File("Logs/log.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// Use Serilog instead of built-in logging providers
builder.Host.UseSerilog();

// Do NOT use AddFile or other built-in providers
// builder.Logging.ClearProviders(); <-- no need for this anymore
// builder.Logging.AddConsole();    <-- Serilog already does it
// builder.Logging.AddDebug();      <-- optional, but Serilog handles debug info too
// builder.Logging.AddFile(...);    <-- REMOVE this line

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSignalR();

builder.Services.AddScoped<DBHelper>();
builder.Services.AddScoped<TableTab.AccountQuery.AccountQueryDB>();
builder.Services.AddScoped<TableTab.Services.RegisterService>();
builder.Services.AddScoped<TableTab.Services.LoginService>();
builder.Services.AddScoped<TableTab.Services.AccountService>();
builder.Services.AddScoped<OrderHelper>();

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

app.MapHub<OrderHub>("/orderHub");
app.MapRazorPages();
app.MapFallbackToPage("/ManualCode");

app.Run();
