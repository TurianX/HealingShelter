using HealingShelter.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity; // Required

var builder = WebApplication.CreateBuilder(args);

// 1. Add Database Service
builder.Services.AddDbContext<HsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Add Identity Services (User/Role management)
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<HsDbContext>()
    .AddDefaultTokenProviders();

// 3. Configure Password Rules (Optional: Simple for development)
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 4;
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

// 4. Run the Seeder (Create Admin if not exists)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try 
    {
        await DbSeeder.SeedRolesAndAdminAsync(services);
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error seeding database: " + ex.Message);
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();

// 5. Enable Authentication & Authorization
app.UseAuthentication(); // <--- Check who they are
app.UseAuthorization();  // <--- Check what they can do

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Main}/{action=Main}/{id?}");

app.Run();