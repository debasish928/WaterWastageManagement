using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WaterWastageManagement;
using WaterWastageManagement.Models;
using WaterWastageManagement.Services; // Ensure your Services folder is here

var builder = WebApplication.CreateBuilder(args);

// 1. Add Database Context
builder.Services.AddDbContext<ProjectContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ProjectCon")));

// 2. Add Identity (Required for UserManager)
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ProjectContext>()
    .AddDefaultTokenProviders();

// 3. Add Custom Services
builder.Services.AddTransient<PasswordSecurityService>();
builder.Services.AddTransient<IEmailService, EmailService>(); // Your automated Welcome Email service

// 4. Add MVC & Session
builder.Services.AddControllersWithViews();
builder.Services.AddSession();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 5. Authentication & Authorization (Order matters!)
app.UseSession();
app.UseAuthentication(); // Must come before UseAuthorization
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=User}/{action=Login}/{id?}");

app.Run();