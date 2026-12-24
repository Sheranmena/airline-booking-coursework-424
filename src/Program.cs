using AirlineBooking424.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Регистрация служб.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AirlineDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AirlineDb")));
builder.Services.AddAuthentication("AirlineCookie").AddCookie("AirlineCookie", options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Denied";
});
builder.Services.AddAuthorization();
builder.Services.AddScoped<Microsoft.AspNetCore.Identity.IPasswordHasher<AirlineBooking424.Models.Customer>, Microsoft.AspNetCore.Identity.PasswordHasher<AirlineBooking424.Models.Customer>>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AirlineDbContext>();
    db.Database.EnsureCreated();
    if (!db.Flights.Any())
    {
        db.Flights.AddRange(
            new() { Number = "АВ101", Origin = "Санкт-Петербург", Destination = "Москва", DepartureUtc = new(2027, 1, 15, 7, 0, 0, DateTimeKind.Utc), ArrivalUtc = new(2027, 1, 15, 8, 30, 0, DateTimeKind.Utc), EconomyCapacity = 120, VipCapacity = 12, EconomyFare = 6500, VipFare = 18500 },
            new() { Number = "АВ102", Origin = "Москва", Destination = "Санкт-Петербург", DepartureUtc = new(2027, 1, 15, 18, 0, 0, DateTimeKind.Utc), ArrivalUtc = new(2027, 1, 15, 19, 30, 0, DateTimeKind.Utc), EconomyCapacity = 120, VipCapacity = 12, EconomyFare = 6800, VipFare = 19000 },
            new() { Number = "АВ205", Origin = "Санкт-Петербург", Destination = "Казань", DepartureUtc = new(2027, 1, 18, 9, 15, 0, DateTimeKind.Utc), ArrivalUtc = new(2027, 1, 18, 11, 10, 0, DateTimeKind.Utc), EconomyCapacity = 90, VipCapacity = 8, EconomyFare = 8200, VipFare = 22000 },
            new() { Number = "АВ206", Origin = "Казань", Destination = "Санкт-Петербург", DepartureUtc = new(2027, 1, 20, 14, 0, 0, DateTimeKind.Utc), ArrivalUtc = new(2027, 1, 20, 15, 55, 0, DateTimeKind.Utc), EconomyCapacity = 90, VipCapacity = 8, EconomyFare = 7900, VipFare = 21500 },
            new() { Number = "АВ310", Origin = "Москва", Destination = "Сочи", DepartureUtc = new(2027, 2, 2, 6, 40, 0, DateTimeKind.Utc), ArrivalUtc = new(2027, 2, 2, 9, 5, 0, DateTimeKind.Utc), EconomyCapacity = 150, VipCapacity = 15, EconomyFare = 9700, VipFare = 26000 });
        db.SaveChanges();
    }
}

// Настройка HTTP-конвейера.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // HSTS включён для рабочего окружения.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
