using Microsoft.EntityFrameworkCore;
using ProjectWeb.Models.Data.ProjectWorkContext;
using ProjectWeb.Models.Data.Services; 

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ProjectWorkContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<FarmerService>();
builder.Services.AddScoped<OfficerService>();
builder.Services.AddScoped<CropService>();
builder.Services.AddScoped<DiseaseService>();
// ✅ Enable session and HttpContext accessor
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// ✅ Add this before Routing
app.UseStaticFiles();

// ✅ Add session before Authorization
app.UseSession();
app.UseRouting();
app.UseAuthorization();


// Map routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}") // Default now goes to Login
    .WithStaticAssets();

app.Run();
