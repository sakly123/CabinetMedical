using CabinetMedical.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

// ── DbContext ─────────────────────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Identity ──────────────────────────────────────────────────────────────
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// ── Cookie / Login ────────────────────────────────────────────────────────
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// ══════════════════════════════════════════════════════════════════════════
// ⚠️  NE PAS appeler app.Services.AddXxx() après Build()
//     Si tu as un ServiceExtensions.cs, il doit être appelé ICI
//     ex: builder.Services.AddCabinetServices();
// ══════════════════════════════════════════════════════════════════════════

var app = builder.Build();

// ── Pipeline HTTP ─────────────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// ── Seed : Rôles + Utilisateurs par défaut ────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    // Créer les rôles
    foreach (var role in new[] { "Admin", "Secretaire" })
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    // ── Admin ─────────────────────────────────────────────────────────────
    var adminEmail = "admin@cabinet.dz";
    if (await userManager.FindByEmailAsync(adminEmail) == null)
    {
        var adminUser = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };
        await userManager.CreateAsync(adminUser, "Admin@123!");
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }

    // ── Secrétaire ────────────────────────────────────────────────────────
    var secEmail = "secretaire@cabinet.dz";
    if (await userManager.FindByEmailAsync(secEmail) == null)
    {
        var secUser = new IdentityUser
        {
            UserName = secEmail,
            Email = secEmail,
            EmailConfirmed = true
        };
        await userManager.CreateAsync(secUser, "Secr@123!");
        await userManager.AddToRoleAsync(secUser, "Secretaire");
    }
}

// ── Routes ────────────────────────────────────────────────────────────────
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();