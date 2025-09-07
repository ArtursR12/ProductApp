using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;
using WebApp.Services;
using WebApp.Settings;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.User.RequireUniqueEmail = false; 
});

builder.Services.Configure<VatSettings>(builder.Configuration);
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IPriceService, PriceService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var sp = scope.ServiceProvider;
    var ctx = sp.GetRequiredService<ApplicationDbContext>();
    await ctx.Database.EnsureCreatedAsync();

    var roleMgr = sp.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var r in new[] { "admin", "user" })
        if (!await roleMgr.RoleExistsAsync(r))
            await roleMgr.CreateAsync(new IdentityRole(r));

    var userMgr = sp.GetRequiredService<UserManager<IdentityUser>>();

    async Task EnsureUser(string email, string password, string role)
    {
        var username = email;

        var user = await userMgr.FindByNameAsync(username);
        if (user == null)
        {
            user = new IdentityUser
            {
                UserName = username,
                Email = email,
                EmailConfirmed = true
            };
            var res = await userMgr.CreateAsync(user, password);
            if (!res.Succeeded)
                throw new Exception("Failed to create user " + username + ": " +
                                    string.Join("; ", res.Errors.Select(e => e.Description)));
            await userMgr.AddToRoleAsync(user, role);
        }
        else
        {
            bool changed = false;
            if (user.Email != email) { user.Email = email; user.EmailConfirmed = true; changed = true; }
            if (user.UserName != username)
            {
                var rn = await userMgr.SetUserNameAsync(user, username);
                if (!rn.Succeeded) throw new Exception(string.Join("; ", rn.Errors.Select(e => e.Description)));
            }
            if (changed) await userMgr.UpdateAsync(user);
            if (!await userMgr.IsInRoleAsync(user, role))
                await userMgr.AddToRoleAsync(user, role);
        }
    }

    await EnsureUser("admin@example.com", "Admin#12345", "admin");
    await EnsureUser("user@example.com", "User#12345", "user");

    if (!ctx.Products.Any())
    {
        ctx.Products.AddRange(
            new Product { Title = "HDD 1TB", Quantity = 55, Price = 74.09m },
            new Product { Title = "HDD SSD 512GB", Quantity = 102, Price = 190.99m },
            new Product { Title = "RAM DDR4 16GB", Quantity = 47, Price = 80.32m }
        );
        await ctx.SaveChangesAsync();
    }
}

app.Run();
