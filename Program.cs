using Flight.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Enforce lowercase URLs
builder.Services.AddRouting(options =>
{
	options.LowercaseUrls = true;
});

// Add DbContext
builder.Services.AddDbContext<FlightContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("FlightContext")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Flight}/{action=Index}/{id?}/{slug?}");

app.Run();