using Microsoft.EntityFrameworkCore;
using AdminPanel.Infrastructure.Data;

using AdminPanel.Application.Interfaces;
using Microsoft.AspNetCore.Identity;
using AdminPanel.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


// Add this line to register the DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    // This registers the Identity system
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();
    
// Add this exact line right here!
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));



var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    
    // NEW: Grab the UserManager service to handle user creation
    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
    
    context.Database.EnsureCreated();
    
    // Run both seeders!
    DbInitializer.Seed(context);
    await DbInitializer.SeedUserAsync(userManager); // NEW: Creates the admin user
}

// Configure the HTTP r equest pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication(); // Asks: "Who are you?"
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

// MyAdminApp/
// ├── MyAdminApp.sln
// ├── MyAdminApp.Domain/         <-- Entities & Constants
// ├── MyAdminApp.Application/    <-- Interfaces & Logic
// ├── MyAdminApp.Infrastructure/ <-- DB Context & Migrations
// └── MyAdminApp.Web/            <-- Controllers, Views, & Static Files (wwwroot)