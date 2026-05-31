using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using baitap.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<baitap.Models.ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<Microsoft.AspNetCore.Identity.IdentityUser, Microsoft.AspNetCore.Identity.IdentityRole>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddDefaultTokenProviders()
    .AddDefaultUI()
    .AddEntityFrameworkStores<baitap.Models.ApplicationDbContext>();

builder.Services.AddScoped<baitap.Repositories.IProductRepository, baitap.Repositories.EFProductRepository>();
builder.Services.AddScoped<baitap.Repositories.ICategoryRepository, baitap.Repositories.EFCategoryRepository>();
builder.Services.AddRazorPages();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}");
app.MapRazorPages();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<baitap.Models.ApplicationDbContext>();
    if (!context.Categories.Any(c => c.Name == "Laptop"))
    {
        context.Categories.Add(new baitap.Models.Category { Name = "Laptop" });
    }
    if (!context.Categories.Any(c => c.Name == "Thực phẩm"))
    {
        context.Categories.Add(new baitap.Models.Category { Name = "Thực phẩm" });
    }
    context.SaveChanges();
}

app.Run();
