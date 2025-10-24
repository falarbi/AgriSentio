using Microsoft.AspNetCore.Authentication.Cookies;
using ProjectWeb.Models.Data.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Register DbContext (if not already) and UserService
// builder.Services.AddDbContext<ProjectWorkContext.ProjectWorkContext>(options => ...); // keep your existing DbContext registration
builder.Services.AddScoped<UserService>();
builder.Services.AppDbContext<ProjectWorkContext.ProjectWorkContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Cookie authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "ProjectWebAuth";
    });

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();