using AirlineBooking424.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AirlineBooking424.Controllers;

public class FlightsController(AirlineDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? origin, string? destination, DateTime? date)
    {
        var q = db.Flights.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(origin)) q = q.Where(x => x.Origin.Contains(origin));
        if (!string.IsNullOrWhiteSpace(destination)) q = q.Where(x => x.Destination.Contains(destination));
        if (date.HasValue) q = q.Where(x => x.DepartureUtc.Date == date.Value.Date);
        ViewBag.Origin = origin; ViewBag.Destination = destination; ViewBag.Date = date?.ToString("yyyy-MM-dd");
        return View(await q.OrderBy(x => x.DepartureUtc).ToListAsync());
    }
}
