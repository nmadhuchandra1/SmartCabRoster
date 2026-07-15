using SmartCabRoster.Components;
using SmartCabRoster.Models;
using SmartCabRoster.Services;
using SmartCabRoster.Services.AI;
using SmartCabRoster.Services.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register CSV Data Services
builder.Services.AddScoped(typeof(ICsvDataService<>), typeof(CsvDataService<>));

// Register Business Services
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<ICabService, CabService>();
builder.Services.AddScoped<IDriverService, DriverService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<IRouteOptimizationService, RouteOptimizationService>();

// Register AI Services
builder.Services.AddScoped<IClusteringService, ClusteringService>();

// Register session state for role switching (demo feature) - must be Singleton to share across components
builder.Services.AddSingleton<AppState>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
