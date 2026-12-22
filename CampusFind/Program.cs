
using CampusFind.Data;
using CampusFind.Models;
using CampusFind.Interfaces;
using CampusFind.Repositories;
using CampusFind.Hubs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();

builder.Services.AddScoped<ILostItemRepository, LostItemRepository>();
builder.Services.AddScoped<IFoundItemRepository, FoundItemRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IClaimRepository, ClaimRepository>();

builder.Services.AddScoped<IRepository<LostItem>>(sp =>
    new Repository<LostItem>(
        sp.GetRequiredService<IDbConnectionFactory>(),
        "LostItems",
        "LostItemId"));

builder.Services.AddScoped<IRepository<FoundItem>>(sp =>
    new Repository<FoundItem>(
        sp.GetRequiredService<IDbConnectionFactory>(),
        "FoundItems",
        "FoundItemId"));

builder.Services.AddScoped<IRepository<Category>>(sp =>
    new Repository<Category>(
        sp.GetRequiredService<IDbConnectionFactory>(),
        "Categories",
        "CategoryId"));

builder.Services.AddMemoryCache();

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddSignalR();

builder.Services.AddControllersWithViews();

var app = builder.Build();

await IdentitySeeder.SeedAsync(app.Services, app.Configuration);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapHub<NotificationsHub>("/notificationsHub");

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
