using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5001");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequiredLength = 6;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

await InitializeDatabaseAsync(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();

static async Task InitializeDatabaseAsync(IServiceProvider services)
{
    using var scope = services.CreateScope();

    var database = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await database.Database.EnsureCreatedAsync();

    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    const string administratorRole = "Administrator";

    if (!await roleManager.RoleExistsAsync(administratorRole))
    {
        await roleManager.CreateAsync(new IdentityRole(administratorRole));
    }

    if (await database.ExerciseTypes.AnyAsync())
    {
        return;
    }

    database.ExerciseTypes.AddRange(
        new ExerciseType { Name = "Przysiad" },
        new ExerciseType { Name = "Wyciskanie sztangi" },
        new ExerciseType { Name = "Martwy ciąg" });

    await database.SaveChangesAsync();
}
