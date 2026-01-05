using Microsoft.EntityFrameworkCore;
using TripBookingSystem;

var builder = WebApplication.CreateBuilder(args);

// ======= Services =======
builder.Services.AddControllersWithViews();

// DbContext
builder.Services.AddDbContext<TripBookingDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Dependency Injection
builder.Services.AddScoped<ICategory,ClsCategory>();
builder.Services.AddScoped<ICountry,ClsCountry>();
builder.Services.AddScoped<ICity,ClsCity>();
builder.Services.AddScoped<ITrip,ClsTrip>();
builder.Services.AddScoped<IImage,ClsImage>();
builder.Services.AddScoped<IBooking,ClsBooking>();



var app = builder.Build();

// ======= Middleware =======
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

// ======= Routing =======

// ✅ Area Route أولًا
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

// ✅ Default Route بعد Area
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
