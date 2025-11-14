using ABCRetailers.Data;
using ABCRetailers.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ======================================================
// DATABASE
// ======================================================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// ======================================================
// MVC + Views
// ======================================================
builder.Services.AddControllersWithViews();

// ======================================================
// SESSION & HTTP CONTEXT
// ======================================================
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromMinutes(60);
});
builder.Services.AddHttpContextAccessor();

// ======================================================
// HTTP CLIENT FOR FUNCTIONS API
// ======================================================
builder.Services.AddHttpClient("Functions", client =>
{
    var baseUrl = builder.Configuration["Functions:BaseUrl"];

    if (string.IsNullOrWhiteSpace(baseUrl))
    {
        client.BaseAddress = new Uri("http://localhost/");
    }
    else
    {
        client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/api/");
    }

    client.Timeout = TimeSpan.FromSeconds(100);
});

// ======================================================
// REGISTER YOUR Services
// ======================================================
builder.Services.AddScoped<IFunctionsApi, FunctionsApiClient>();

// ======================================================
// BUILD APP
// ======================================================
var app = builder.Build();

// ======================================================
// MIDDLEWARE
// ======================================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();