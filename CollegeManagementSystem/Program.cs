using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using CollegeManagementSystem.Seed;
using CollegeManagementSystem.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 6,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
            sqlOptions.CommandTimeout(120);
        });
});

builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddTransient<EmailService>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

builder.Services.AddRazorPages(options =>
{
    // Admin-only master-data and financial-management sections.
    options.Conventions.AuthorizeFolder("/Students", "AdminOnly");
    options.Conventions.AuthorizeFolder("/Teachers", "AdminOnly");
    options.Conventions.AuthorizeFolder("/Courses", "AdminOnly");
    options.Conventions.AuthorizeFolder("/Departments", "AdminOnly");
    options.Conventions.AuthorizeFolder("/Fees", "AdminOnly");
    options.Conventions.AuthorizeFolder("/Exams", "AdminOnly");

    // Teachers can work with academic records; Admin retains full access.
    options.Conventions.AuthorizeFolder("/Attendance", "TeacherOrAdmin");
    options.Conventions.AuthorizeFolder("/Marks", "TeacherOrAdmin");

    // Until row-level write checks are added to every mutation handler,
    // keep create/edit/delete restricted to Admin. Teachers retain assigned-record views.
    foreach (var page in new[] { "/Attendance/Create", "/Attendance/Edit", "/Attendance/Delete",
                                 "/Marks/Create", "/Marks/Edit", "/Marks/Delete" })
    {
        options.Conventions.AuthorizePage(page, "AdminOnly");
    }

    // Results page applies per-role row-level filtering in its PageModel.
    options.Conventions.AuthorizeFolder("/Result", "AuthenticatedUser");
    options.Conventions.AuthorizeFolder("/Dashboard", "AuthenticatedUser");
    options.Conventions.AuthorizeFolder("/StudentPortal", "StudentOnly");
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AuthenticatedUser", policy => policy.RequireAuthenticatedUser());
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("TeacherOrAdmin", policy => policy.RequireRole("Admin", "Teacher"));
    options.AddPolicy("StudentOnly", policy => policy.RequireRole("Student"));
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.MapRazorPages();

await DbSeeder.SeedAsync(app.Services);

app.Run();
